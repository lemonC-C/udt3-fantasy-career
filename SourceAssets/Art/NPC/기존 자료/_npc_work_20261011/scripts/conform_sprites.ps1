[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$InputRoot,
    [Parameter(Mandatory = $true)][string]$OutputRoot,
    [Parameter(Mandatory = $true)][string]$LandmarksJson,
    [switch]$Force,
    [ValidateRange(1, 32)][int]$GeometryAlpha = 8,
    [ValidateRange(1, 4)][int]$Supersample = 2
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Get-AbsolutePath([string]$Path) {
    if ($Path -notmatch '^(?:[A-Za-z]:[\\/]|\\\\[^\\/]+[\\/][^\\/]+(?:[\\/]|$))') {
        throw "A fully qualified drive or UNC path is required: $Path"
    }
    return [System.IO.Path]::GetFullPath($Path).TrimEnd([char[]]"\/")
}
function Test-InDirectory([string]$Path, [string]$Directory) {
    return $Path.StartsWith($Directory + [System.IO.Path]::DirectorySeparatorChar, [System.StringComparison]::OrdinalIgnoreCase)
}
function Assert-NoReparseParent([string]$Path) {
    $cursor = $Path
    while ($cursor) {
        if (Test-Path -LiteralPath $cursor) {
            $entry = Get-Item -LiteralPath $cursor -Force
            if (($entry.Attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) {
                throw "Reparse points are not allowed in the output path: $cursor"
            }
        }
        $parent = [System.IO.Path]::GetDirectoryName($cursor)
        if ($parent -eq $cursor) { break }
        $cursor = $parent
    }
}
function Get-OptionalProperty($Object, [string]$Name, $Default) {
    $property = $Object.PSObject.Properties[$Name]
    if ($null -eq $property) { return $Default }
    return $property.Value
}
function Write-Json([string]$Path, $Object) {
    $json = ConvertTo-Json -InputObject $Object -Depth 30
    [System.IO.File]::WriteAllText($Path, $json, [System.Text.UTF8Encoding]::new($false))
}

$inputDirectory = Get-AbsolutePath $InputRoot
$outputDirectory = Get-AbsolutePath $OutputRoot
$landmarksPath = Get-AbsolutePath $LandmarksJson
if (-not (Test-Path -LiteralPath $inputDirectory -PathType Container)) { throw 'InputRoot does not exist.' }
if (-not (Test-Path -LiteralPath $landmarksPath -PathType Leaf)) { throw 'LandmarksJson does not exist.' }
if ($outputDirectory -eq [System.IO.Path]::GetPathRoot($outputDirectory).TrimEnd([char[]]"\/")) { throw 'OutputRoot cannot be a drive/share root.' }
if ($outputDirectory.Equals($inputDirectory, [System.StringComparison]::OrdinalIgnoreCase) -or
    (Test-InDirectory $inputDirectory $outputDirectory) -or (Test-InDirectory $outputDirectory $inputDirectory)) {
    throw 'OutputRoot must be separate from InputRoot and cannot be its ancestor or descendant.'
}
if ((Test-InDirectory $landmarksPath $outputDirectory) -or $landmarksPath.Equals($outputDirectory, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw 'The landmarks input cannot be inside OutputRoot.'
}
Assert-NoReparseParent $outputDirectory

$markerPath = Join-Path $outputDirectory 'NPC_OUTPUT_INFO.json'
if (Test-Path -LiteralPath $outputDirectory) {
    if (-not $Force) { throw 'OutputRoot already exists. Choose a new folder or use -Force for a previously marked conformance output.' }
    if (-not (Test-Path -LiteralPath $markerPath -PathType Leaf)) { throw '-Force requires an existing conformance ownership marker; arbitrary folders cannot be overwritten.' }
    $marker = Get-Content -LiteralPath $markerPath -Raw | ConvertFrom-Json
    if ($marker.tool -ne 'UDT3-NPC-conform-v1' -or
        -not $marker.input_root.Equals($inputDirectory, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw 'The output ownership marker does not match this input.'
    }
}

Add-Type -AssemblyName System.Drawing
if ($null -eq ('UDT3.NpcConform.Engine' -as [type])) {
    $drawingAssemblyDirectory = [System.IO.Path]::GetDirectoryName([System.Drawing.Bitmap].Assembly.Location)
    $drawingReferences = @([System.Drawing.Bitmap].Assembly.Location, [System.Drawing.Rectangle].Assembly.Location)
    # .NET10 exposes Windows drawing interfaces from these companion assemblies.
    $drawingReferences += @(Get-ChildItem -LiteralPath $drawingAssemblyDirectory -Filter 'System.Private.Windows*.dll' -File | Select-Object -ExpandProperty FullName)
    $drawingReferences = $drawingReferences | Select-Object -Unique
    Add-Type -ReferencedAssemblies $drawingReferences -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace UDT3.NpcConform {
    public sealed class Stats {
        public string Path;
        public int Width, Height, Left, Top, Right, Bottom;
        public int[] RowLeft, RowRight;
        public int MinAlpha, MaxAlpha;
        public long TransparentPixels, OpaquePixels;
        public double BoxHeight { get { return Bottom - Top; } }
        public double BoxCenterX { get { return (Left + Right) * 0.5; } }
    }
    public sealed class Warp {
        public Stats Source;
        public string RelativePath, Character;
        public string LandmarkMethod;
        public double FaceWidth, FaceCenterX, CrownY, ChinY, NeckY;
        public double TargetFaceWidth, TargetHeight, TargetTop;
        public double HeadScale, BodyScaleY, BodyScaleX, BodyWidthFactor = 1;
        public double NativeRelativeScale, XOffset, ExtentLeft, ExtentRight;
        public int TargetWidth = 512, TargetCanvasHeight = 1024, FeetBaseline = 984;

        public double Y(double sourceY) {
            double headEnd = Source.Top + (ChinY - Source.Top);
            double headLength = headEnd - Source.Top;
            if (sourceY <= ChinY) return TargetTop + (sourceY - Source.Top) * HeadScale;
            double band = NeckY - ChinY;
            double headBottom = TargetTop + headLength * HeadScale;
            if (sourceY < NeckY) {
                double u = (sourceY - ChinY) / band;
                return headBottom + HeadScale * band * u +
                    (BodyScaleY - HeadScale) * band * (u * u * u - 0.5 * u * u * u * u);
            }
            return headBottom + band * (HeadScale + BodyScaleY) * 0.5 + (sourceY - NeckY) * BodyScaleY;
        }
        public double InverseY(double targetY) {
            double headBottom = Y(ChinY), neckBottom = Y(NeckY);
            if (targetY <= headBottom) return Source.Top + (targetY - TargetTop) / HeadScale;
            if (targetY >= neckBottom) return NeckY + (targetY - neckBottom) / BodyScaleY;
            double lo = ChinY, hi = NeckY;
            for (int i = 0; i < 32; i++) {
                double mid = (lo + hi) * 0.5;
                if (Y(mid) < targetY) lo = mid; else hi = mid;
            }
            return (lo + hi) * 0.5;
        }
        public double XScale(double sourceY, double widthFactor) {
            double bodyScale = BodyScaleX * widthFactor;
            if (sourceY <= ChinY) return HeadScale;
            if (sourceY >= NeckY) return bodyScale;
            double u = (sourceY - ChinY) / (NeckY - ChinY);
            double blend = u * u * (3 - 2 * u);
            return HeadScale + (bodyScale - HeadScale) * blend;
        }
        public double[] Extents(double widthFactor) {
            double left = Double.PositiveInfinity, right = Double.NegativeInfinity;
            for (int y = Source.Top; y < Source.Bottom; y++) {
                if (Source.RowRight[y] <= Source.RowLeft[y]) continue;
                double scale = XScale(y + 0.5, widthFactor);
                left = Math.Min(left, (Source.RowLeft[y] - FaceCenterX) * scale);
                right = Math.Max(right, (Source.RowRight[y] - FaceCenterX) * scale);
            }
            return new double[] { left, right };
        }
        public void SetBodyWidthFactor(double factor) {
            BodyWidthFactor = factor;
            double[] ext = Extents(factor);
            ExtentLeft = ext[0]; ExtentRight = ext[1];
            XOffset = TargetWidth * 0.5 - (ExtentLeft + ExtentRight) * 0.5;
        }
    }

    public static class Engine {
        private static byte[] ReadPixels(string path, out int width, out int height) {
            using (Image original = Image.FromFile(path))
            using (Bitmap bitmap = new Bitmap(original.Width, original.Height, PixelFormat.Format32bppArgb)) {
                using (Graphics graphics = Graphics.FromImage(bitmap)) {
                    graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                    graphics.DrawImageUnscaled(original, 0, 0);
                }
                width = bitmap.Width; height = bitmap.Height;
                BitmapData locked = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try {
                    byte[] result = new byte[width * height * 4];
                    for (int y = 0; y < height; y++) Marshal.Copy(IntPtr.Add(locked.Scan0, y * locked.Stride), result, y * width * 4, width * 4);
                    return result;
                } finally { bitmap.UnlockBits(locked); }
            }
        }
        public static Stats Analyze(string path, int geometryAlpha) {
            int width, height;
            byte[] data = ReadPixels(path, out width, out height);
            Stats s = new Stats { Path = path, Width = width, Height = height, Left = width, Top = height,
                Right = 0, Bottom = 0, RowLeft = new int[height], RowRight = new int[height], MinAlpha = 255, MaxAlpha = 0 };
            for (int y = 0; y < height; y++) {
                s.RowLeft[y] = width;
                for (int x = 0; x < width; x++) {
                    int alpha = data[(y * width + x) * 4 + 3];
                    s.MinAlpha = Math.Min(s.MinAlpha, alpha); s.MaxAlpha = Math.Max(s.MaxAlpha, alpha);
                    if (alpha == 0) s.TransparentPixels++; if (alpha == 255) s.OpaquePixels++;
                    if (alpha < geometryAlpha) continue;
                    s.Left = Math.Min(s.Left, x); s.Top = Math.Min(s.Top, y);
                    s.Right = Math.Max(s.Right, x + 1); s.Bottom = Math.Max(s.Bottom, y + 1);
                    s.RowLeft[y] = Math.Min(s.RowLeft[y], x); s.RowRight[y] = Math.Max(s.RowRight[y], x + 1);
                }
            }
            if (s.Right <= s.Left || s.Bottom <= s.Top) throw new InvalidDataException("Empty alpha silhouette: " + path);
            return s;
        }
        public static Warp CreateWarp(Stats source, string relativePath, string character,
            double faceWidth, double faceCenterX, double crownY, double chinY, double neckY,
            double targetFaceWidth, double targetHeight, double nativeScale, string landmarkMethod) {
            if (faceWidth <= 0 || faceCenterX < 0 || faceCenterX >= source.Width ||
                crownY < source.Top - 8 || crownY >= chinY || chinY >= neckY || neckY >= source.Bottom)
                throw new ArgumentException("Invalid head landmarks: " + relativePath);
            if (targetHeight <= 0 || targetHeight > 960) throw new ArgumentException("Target height must be greater than0 and at most960.");
            if (targetFaceWidth <= 0 || targetFaceWidth > 200) throw new ArgumentException("Target face width must be greater than0 and at most200.");
            Warp w = new Warp { Source = source, RelativePath = relativePath, Character = character,
                FaceWidth = faceWidth, FaceCenterX = faceCenterX, CrownY = crownY, ChinY = chinY, NeckY = neckY,
                TargetFaceWidth = targetFaceWidth, TargetHeight = targetHeight,
                NativeRelativeScale = nativeScale, LandmarkMethod = landmarkMethod };
            w.TargetTop = w.FeetBaseline - targetHeight;
            w.HeadScale = targetFaceWidth / faceWidth;
            double band = neckY - chinY;
            double remainingSource = source.Bottom - neckY + band * 0.5;
            w.BodyScaleY = (targetHeight - w.HeadScale * (chinY - source.Top + band * 0.5)) / remainingSource;
            w.BodyScaleX = targetHeight / source.BoxHeight;
            if (w.BodyScaleY <= 0) throw new ArgumentException("Head target leaves no room for the body: " + relativePath);
            w.SetBodyWidthFactor(1);
            return w;
        }
        public static double CommonBodyWidthFactor(Warp[] variants, double maxWidth) {
            Func<double, bool> fits = delegate(double factor) {
                foreach (Warp w in variants) { double[] ext = w.Extents(factor); if (ext[1] - ext[0] > maxWidth) return false; }
                return true;
            };
            if (fits(1)) return 1;
            if (!fits(0.01)) throw new ArgumentException("Head/raised props cannot fit the safe canvas width without changing target face width.");
            double lo = 0.01, hi = 1;
            for (int i = 0; i < 40; i++) { double mid = (lo + hi) * 0.5; if (fits(mid)) lo = mid; else hi = mid; }
            return lo;
        }
        private static void Sample(byte[] data, int width, int height, double x, double y,
            ref double sumB, ref double sumG, ref double sumR, ref double sumA) {
            x -= 0.5; y -= 0.5;
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            double fx = x - ix, fy = y - iy;
            for (int dy = 0; dy < 2; dy++) for (int dx = 0; dx < 2; dx++) {
                int px = ix + dx, py = iy + dy;
                if (px < 0 || py < 0 || px >= width || py >= height) continue;
                double weight = (dx == 0 ? 1 - fx : fx) * (dy == 0 ? 1 - fy : fy);
                int p = (py * width + px) * 4;
                double alpha = data[p + 3] / 255.0;
                double aw = alpha * weight;
                sumA += aw; sumB += data[p] * aw; sumG += data[p + 1] * aw; sumR += data[p + 2] * aw;
            }
        }
        private static byte ClampByte(double value) { return (byte)Math.Max(0, Math.Min(255, Math.Round(value))); }
        public static void Render(Warp w, string outputPath, int supersample) {
            int sourceWidth, sourceHeight;
            byte[] source = ReadPixels(w.Source.Path, out sourceWidth, out sourceHeight);
            byte[] output = new byte[w.TargetWidth * w.TargetCanvasHeight * 4];
            double sampleCount = supersample * supersample;
            double[] ys = new double[supersample], scales = new double[supersample];
            for (int y = 0; y < w.TargetCanvasHeight; y++) {
                for (int sy = 0; sy < supersample; sy++) {
                    ys[sy] = w.InverseY(y + (sy + 0.5) / supersample);
                    scales[sy] = w.XScale(ys[sy], w.BodyWidthFactor);
                }
                for (int x = 0; x < w.TargetWidth; x++) {
                    double b = 0, g = 0, r = 0, a = 0;
                    for (int sy = 0; sy < supersample; sy++) for (int sx = 0; sx < supersample; sx++) {
                        double sourceX = (x + (sx + 0.5) / supersample - w.XOffset) / scales[sy] + w.FaceCenterX;
                        Sample(source, sourceWidth, sourceHeight, sourceX, ys[sy], ref b, ref g, ref r, ref a);
                    }
                    int p = (y * w.TargetWidth + x) * 4;
                    byte alpha = ClampByte(a * 255.0 / sampleCount);
                    if (alpha == 0 || a <= 0) continue;
                    output[p] = ClampByte(b / a); output[p + 1] = ClampByte(g / a);
                    output[p + 2] = ClampByte(r / a); output[p + 3] = alpha;
                }
            }
            using (Bitmap bitmap = new Bitmap(w.TargetWidth, w.TargetCanvasHeight, PixelFormat.Format32bppArgb)) {
                BitmapData locked = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                try { for (int y = 0; y < bitmap.Height; y++) Marshal.Copy(output, y * bitmap.Width * 4, IntPtr.Add(locked.Scan0, y * locked.Stride), bitmap.Width * 4); }
                finally { bitmap.UnlockBits(locked); }
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }
    }
}
'@
}

$landmarks = Get-Content -LiteralPath $landmarksPath -Raw | ConvertFrom-Json
$characterProperties = $landmarks.characters.PSObject.Properties
$inputFiles = @(Get-ChildItem -LiteralPath $inputDirectory -Filter '*.png' -File -Recurse | Sort-Object FullName)
if ($inputFiles.Count -eq 0) { throw 'No input PNG files found.' }
$warps = [System.Collections.Generic.List[UDT3.NpcConform.Warp]]::new()
$settingsByCharacter = @{}

foreach ($property in $characterProperties) {
    $characterName = $property.Name
    $settings = $property.Value
    $gender = [string]$settings.gender
    if ($gender -notin @('male', 'female')) { throw "Specify male/female gender for $characterName." }
    $normalRelative = ([string]$settings.normal).Replace('/', [System.IO.Path]::DirectorySeparatorChar)
    $normalPath = Get-AbsolutePath (Join-Path $inputDirectory $normalRelative)
    if (-not (Test-InDirectory $normalPath $inputDirectory) -or -not (Test-Path -LiteralPath $normalPath -PathType Leaf)) { throw "Normal image must be an existing file inside InputRoot: $characterName" }
    $normalStats = [UDT3.NpcConform.Engine]::Analyze($normalPath, $GeometryAlpha)
    $defaultHeight = if ($characterName -eq 'Martha') { 850 } elseif ($gender -eq 'male') { 930 } else { 900 }
    $defaultFace = if ($gender -eq 'male') { 90 } else { 83 }
    $settingsByCharacter[$characterName] = @{
        Settings = $settings; NormalPath = $normalPath; NormalStats = $normalStats
        TargetHeight = [double](Get-OptionalProperty $settings 'target_height' $defaultHeight)
        TargetFaceWidth = [double](Get-OptionalProperty $settings 'target_face_width' $defaultFace)
    }
}

foreach ($file in $inputFiles) {
    $relative = $file.FullName.Substring($inputDirectory.Length + 1).Replace('\', '/')
    $characterName = $relative.Split('/')[0]
    if (-not $settingsByCharacter.ContainsKey($characterName)) { throw "No landmark settings for input character: $relative" }
    $group = $settingsByCharacter[$characterName]
    $settings = $group.Settings
    $normalStats = $group.NormalStats
    $stats = [UDT3.NpcConform.Engine]::Analyze($file.FullName, $GeometryAlpha)
    $nativeScale = $stats.BoxHeight / $normalStats.BoxHeight
    $faceWidth = [double]$settings.face_width * $nativeScale
    $faceCenter = $stats.BoxCenterX + ([double]$settings.face_center_x - $normalStats.BoxCenterX) * $nativeScale
    $crown = $stats.Top + ([double]$settings.crown_y - $normalStats.Top) * $nativeScale
    $chin = $stats.Top + ([double]$settings.chin_y - $normalStats.Top) * $nativeScale
    $neck = $stats.Top + ([double]$settings.neck_transition_y - $normalStats.Top) * $nativeScale
    $method = 'inferred_from_normal_alpha_bbox_height'
    if ($file.FullName.Equals($group.NormalPath, [System.StringComparison]::OrdinalIgnoreCase)) { $method = 'measured_normal' }
    $overrides = Get-OptionalProperty $settings 'overrides' $null
    if ($null -ne $overrides) {
        $overrideProperty = $overrides.PSObject.Properties[$relative]
        if ($null -ne $overrideProperty) {
            $override = $overrideProperty.Value
            $faceWidth = [double](Get-OptionalProperty $override 'face_width' $faceWidth)
            $faceCenter = [double](Get-OptionalProperty $override 'face_center_x' $faceCenter)
            $crown = [double](Get-OptionalProperty $override 'crown_y' $crown)
            $chin = [double](Get-OptionalProperty $override 'chin_y' $chin)
            $neck = [double](Get-OptionalProperty $override 'neck_transition_y' $neck)
            $method = 'per_image_override'
        }
    }
    $warp = [UDT3.NpcConform.Engine]::CreateWarp($stats, $relative, $characterName, $faceWidth, $faceCenter,
        $crown, $chin, $neck, $group.TargetFaceWidth, $group.TargetHeight, $nativeScale, $method)
    $warps.Add($warp)
}

$groupResults = @()
foreach ($grouping in ($warps | Group-Object Character)) {
    $variants = [UDT3.NpcConform.Warp[]]@($grouping.Group)
    $widthFactor = [UDT3.NpcConform.Engine]::CommonBodyWidthFactor($variants, 464)
    foreach ($warp in $variants) { $warp.SetBodyWidthFactor($widthFactor) }
    if ($widthFactor -lt 0.85) { Write-Warning "$($grouping.Name) requires body horizontal factor $([Math]::Round($widthFactor, 3)); review wide gestures/build in the output." }
    $groupResults += [pscustomobject]@{ character = $grouping.Name; count = $variants.Length; common_body_width_factor = $widthFactor; safe_width = 464 }
}

if (-not (Test-Path -LiteralPath $outputDirectory)) { New-Item -ItemType Directory -Path $outputDirectory | Out-Null }
Write-Json $markerPath ([pscustomobject]@{ tool = 'UDT3-NPC-conform-v1'; input_root = $inputDirectory; output_root = $outputDirectory })
$imageResults = @()
$processed = 0
foreach ($warp in $warps) {
    $destination = Get-AbsolutePath (Join-Path $outputDirectory $warp.RelativePath.Replace('/', [System.IO.Path]::DirectorySeparatorChar))
    if (-not (Test-InDirectory $destination $outputDirectory)) { throw 'Output destination escaped OutputRoot.' }
    Assert-NoReparseParent $destination
    $destinationParent = [System.IO.Path]::GetDirectoryName($destination)
    if (-not (Test-Path -LiteralPath $destinationParent)) { New-Item -ItemType Directory -Path $destinationParent -Force | Out-Null }
    $temporary = $destination + '.writing-' + [Guid]::NewGuid().ToString('N') + '.png'
    try {
        [UDT3.NpcConform.Engine]::Render($warp, $temporary, $Supersample)
        $verified = [UDT3.NpcConform.Engine]::Analyze($temporary, $GeometryAlpha)
        $nonzero = [UDT3.NpcConform.Engine]::Analyze($temporary, 1)
        if ($verified.Width -ne 512 -or $verified.Height -ne 1024 -or $verified.MinAlpha -ne 0) { throw "Output verification failed: $($warp.RelativePath)" }
        Move-Item -LiteralPath $temporary -Destination $destination -Force:$Force
        $imageResults += [pscustomobject]@{
            relative_path = $warp.RelativePath; character = $warp.Character; source = $warp.Source.Path; output = $destination
            native_size = @($warp.Source.Width, $warp.Source.Height); output_size = @(512, 1024); mode = 'RGBA'
            native_bbox = @($warp.Source.Left, $warp.Source.Top, $warp.Source.Right, $warp.Source.Bottom)
            output_bbox_geometry = @($verified.Left, $verified.Top, $verified.Right, $verified.Bottom)
            output_bbox_nonzero = @($nonzero.Left, $nonzero.Top, $nonzero.Right, $nonzero.Bottom)
            landmark_method = $warp.LandmarkMethod; native_relative_scale = $warp.NativeRelativeScale
            landmarks = [pscustomobject]@{ face_width = $warp.FaceWidth; face_center_x = $warp.FaceCenterX; crown_y = $warp.CrownY; chin_y = $warp.ChinY; neck_transition_y = $warp.NeckY }
            geometry = [pscustomobject]@{
                target_face_width = $warp.TargetFaceWidth; target_height = $warp.TargetHeight; feet_baseline = 984
                head_uniform_scale = $warp.HeadScale; body_vertical_scale = $warp.BodyScaleY
                body_horizontal_scale = $warp.BodyScaleX * $warp.BodyWidthFactor; common_body_width_factor = $warp.BodyWidthFactor
                silhouette_center_x = 256; mapped_face_center_x = $warp.XOffset
                mapped_crown_y = $warp.Y($warp.CrownY); mapped_chin_y = $warp.Y($warp.ChinY); mapped_neck_y = $warp.Y($warp.NeckY)
                predicted_bbox = @(($warp.ExtentLeft + $warp.XOffset), $warp.TargetTop, ($warp.ExtentRight + $warp.XOffset), 984)
            }
            alpha = [pscustomobject]@{ min = $verified.MinAlpha; max = $verified.MaxAlpha; transparent_pixels = $verified.TransparentPixels; opaque_pixels = $verified.OpaquePixels }
        }
    } finally {
        if (Test-Path -LiteralPath $temporary) { Remove-Item -LiteralPath $temporary }
    }
    $processed++
    Write-Progress -Activity 'Conforming NPC sprites' -Status $warp.RelativePath -PercentComplete (100 * $processed / $warps.Count)
}
Write-Progress -Activity 'Conforming NPC sprites' -Completed
$manifestPath = Join-Path $outputDirectory 'geometry_manifest.json'
Write-Json $manifestPath ([pscustomobject]@{
    tool = 'UDT3-NPC-conform-v1'; input_root = $inputDirectory; output_root = $outputDirectory; landmarks_source = $landmarksPath
    canvas = @(512, 1024); feet_baseline = 984; geometry_alpha = $GeometryAlpha; supersample = $Supersample
    interpolation = 'premultiplied bilinear with subpixel area samples; smoothly integrated chin-to-collar scale transition'
    alpha_policy = 'preserve source alpha and colors; no component removal or color cleanup'
    landmarks_policy = 'normal native landmarks, inferred variants from significant-alpha bbox height, optional measured per-image overrides'
    characters = $groupResults; images = $imageResults; count = $imageResults.Count
})
Write-Output "Conformed $($imageResults.Count) sprites to $outputDirectory"
Write-Output "Geometry manifest: $manifestPath"
