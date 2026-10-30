# Original native sprites use a single global diagonal affine transform onto1024x2048 RGBA canvases.
# Separate X/Y scale is explicitly authorized to match the user comparison; no local head/body warp.
# crop_rect is native[x,y,width,height]; anchor_x is an original-image coordinate.
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$PlanJson,
    [Parameter(Mandatory = $true)][string]$OutputRoot,
    [ValidateRange(1, 4)][int]$Supersample = 2,
    [switch]$Force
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
            if (((Get-Item -LiteralPath $cursor -Force).Attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) {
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
    [System.IO.File]::WriteAllText($Path, (ConvertTo-Json -InputObject $Object -Depth 20), [System.Text.UTF8Encoding]::new($false))
}

$planPath = Get-AbsolutePath $PlanJson
$outputDirectory = Get-AbsolutePath $OutputRoot
if (-not (Test-Path -LiteralPath $planPath -PathType Leaf)) { throw 'PlanJson does not exist.' }
if ($outputDirectory -eq [System.IO.Path]::GetPathRoot($outputDirectory).TrimEnd([char[]]"\/")) { throw 'OutputRoot cannot be a drive/share root.' }
if (Test-InDirectory $planPath $outputDirectory) { throw 'The input plan cannot be inside OutputRoot.' }
Assert-NoReparseParent $outputDirectory
$markerPath = Join-Path $outputDirectory 'NPC_REFERENCE_V3_OUTPUT_INFO.json'
if (Test-Path -LiteralPath $outputDirectory) {
    if (-not $Force) { throw 'OutputRoot already exists. This operation requires a new folder, or explicit -Force on its own previous v3 output.' }
    if (-not (Test-Path -LiteralPath $markerPath -PathType Leaf)) { throw '-Force cannot overwrite an unmarked directory.' }
    $marker = Get-Content -LiteralPath $markerPath -Raw | ConvertFrom-Json
    if ($marker.tool -ne 'UDT3-NPC-reference-v3' -or -not $marker.output_root.Equals($outputDirectory, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw 'The v3 ownership marker does not match OutputRoot.'
    }
}

Add-Type -AssemblyName System.Drawing
if ($null -eq ('UDT3.NpcReferenceV3.Engine' -as [type])) {
    $drawingAssemblyDirectory = [System.IO.Path]::GetDirectoryName([System.Drawing.Bitmap].Assembly.Location)
    $drawingReferences = @([System.Drawing.Bitmap].Assembly.Location, [System.Drawing.Rectangle].Assembly.Location)
    $drawingReferences += @(Get-ChildItem -LiteralPath $drawingAssemblyDirectory -Filter 'System.Private.Windows*.dll' -File | Select-Object -ExpandProperty FullName)
    $drawingReferences = $drawingReferences | Select-Object -Unique
    Add-Type -ReferencedAssemblies $drawingReferences -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace UDT3.NpcReferenceV3 {
    public sealed class Stats {
        public int SourceWidth, SourceHeight, CropX, CropY, Width, Height;
        public int Left, Top, Right, Bottom, MinAlpha = 255, MaxAlpha;
        public long TransparentPixels, OpaquePixels;
    }
    public sealed class Transform {
        public string SourcePath, RelativePath, Character, Expression;
        public Stats Source;
        public double ScaleX, ScaleY, AnchorOriginalX, GroundY, TranslateX, TranslateY;
        public double Left, Top, Right, Bottom;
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
                byte[] data = new byte[width * height * 4];
                BitmapData locked = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try {
                    for (int y = 0; y < height; y++) Marshal.Copy(IntPtr.Add(locked.Scan0, y * locked.Stride), data, y * width * 4, width * 4);
                } finally { bitmap.UnlockBits(locked); }
                return data;
            }
        }
        private static byte[] Crop(byte[] input, int sourceWidth, Stats stats) {
            byte[] result = new byte[stats.Width * stats.Height * 4];
            for (int y = 0; y < stats.Height; y++) {
                Buffer.BlockCopy(input, ((stats.CropY + y) * sourceWidth + stats.CropX) * 4,
                    result, y * stats.Width * 4, stats.Width * 4);
            }
            return result;
        }
        public static Stats Analyze(string path, int[] crop, int alphaThreshold) {
            int width, height;
            byte[] original = ReadPixels(path, out width, out height);
            Stats stats = new Stats { SourceWidth = width, SourceHeight = height, CropX = 0, CropY = 0, Width = width, Height = height };
            if (crop != null) {
                if (crop.Length != 4 || crop[0] < 0 || crop[1] < 0 || crop[2] <= 0 || crop[3] <= 0 ||
                    (long)crop[0] + crop[2] > width || (long)crop[1] + crop[3] > height)
                    throw new ArgumentException("crop_rect must be [x,y,width,height] within the original source image: " + path);
                stats.CropX = crop[0]; stats.CropY = crop[1]; stats.Width = crop[2]; stats.Height = crop[3];
            }
            stats.Left = stats.Width; stats.Top = stats.Height;
            for (int y = 0; y < stats.Height; y++) for (int x = 0; x < stats.Width; x++) {
                int alpha = original[((stats.CropY + y) * width + stats.CropX + x) * 4 + 3];
                stats.MinAlpha = Math.Min(stats.MinAlpha, alpha); stats.MaxAlpha = Math.Max(stats.MaxAlpha, alpha);
                if (alpha == 0) stats.TransparentPixels++; if (alpha == 255) stats.OpaquePixels++;
                if (alpha < alphaThreshold) continue;
                stats.Left = Math.Min(stats.Left, x); stats.Top = Math.Min(stats.Top, y);
                stats.Right = Math.Max(stats.Right, x + 1); stats.Bottom = Math.Max(stats.Bottom, y + 1);
            }
            if (stats.Right <= stats.Left || stats.Bottom <= stats.Top) throw new InvalidDataException("The selected source/crop has no alpha silhouette: " + path);
            return stats;
        }
        public static Transform Create(string sourcePath, string relativePath, string character, string expression,
            Stats stats, double scaleX, double scaleY, double anchorOriginalX, double groundY) {
            if (Double.IsNaN(scaleX) || Double.IsInfinity(scaleX) || scaleX <= 0 || scaleX > 32 ||
                Double.IsNaN(scaleY) || Double.IsInfinity(scaleY) || scaleY <= 0 || scaleY > 32)
                throw new ArgumentException("scale_x and scale_y must be positive finite scalars, each at most32: " + relativePath);
            if (Double.IsNaN(anchorOriginalX) || Double.IsInfinity(anchorOriginalX) || Double.IsNaN(groundY) || Double.IsInfinity(groundY))
                throw new ArgumentException("Anchor and ground must be finite: " + relativePath);
            Transform t = new Transform { SourcePath = sourcePath, RelativePath = relativePath, Character = character,
                Expression = expression, Source = stats, ScaleX = scaleX, ScaleY = scaleY, AnchorOriginalX = anchorOriginalX, GroundY = groundY };
            t.TranslateX = 512 - (anchorOriginalX - stats.CropX) * scaleX;
            t.TranslateY = groundY - stats.Bottom * scaleY;
            t.Left = t.TranslateX + stats.Left * scaleX; t.Right = t.TranslateX + stats.Right * scaleX;
            t.Top = t.TranslateY + stats.Top * scaleY; t.Bottom = t.TranslateY + stats.Bottom * scaleY;
            if (t.Left < 32 - 0.000001 || t.Right > 992 + 0.000001 || t.Top < 48 - 0.000001 || t.Bottom > 2000 + 0.000001)
                throw new ArgumentException(String.Format("Significant-alpha bounds would clip the safe canvas: {0} bounds[{1:F3},{2:F3},{3:F3},{4:F3}]; change the supplied axes/anchor/ground.", relativePath, t.Left, t.Top, t.Right, t.Bottom));
            return t;
        }
        private static void Sample(byte[] pixels, int width, int height, double x, double y,
            ref double blue, ref double green, ref double red, ref double alpha) {
            x -= 0.5; y -= 0.5;
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            double fx = x - ix, fy = y - iy;
            for (int dy = 0; dy < 2; dy++) for (int dx = 0; dx < 2; dx++) {
                int px = ix + dx, py = iy + dy;
                if (px < 0 || py < 0 || px >= width || py >= height) continue;
                int p = (py * width + px) * 4;
                double weight = (dx == 0 ? 1 - fx : fx) * (dy == 0 ? 1 - fy : fy);
                double weightedAlpha = pixels[p + 3] * weight / 255.0;
                alpha += weightedAlpha;
                blue += pixels[p] * weightedAlpha; green += pixels[p + 1] * weightedAlpha; red += pixels[p + 2] * weightedAlpha;
            }
        }
        private static byte Byte(double value) { return (byte)Math.Max(0, Math.Min(255, Math.Round(value))); }
        public static void Render(Transform transform, string outputPath, int supersample) {
            int sourceWidth, sourceHeight;
            byte[] original = ReadPixels(transform.SourcePath, out sourceWidth, out sourceHeight);
            byte[] input = Crop(original, sourceWidth, transform.Source);
            byte[] output = new byte[1024 * 2048 * 4];
            double samples = supersample * supersample;
            for (int y = 0; y < 2048; y++) for (int x = 0; x < 1024; x++) {
                double blue = 0, green = 0, red = 0, alpha = 0;
                for (int sy = 0; sy < supersample; sy++) for (int sx = 0; sx < supersample; sx++) {
                    double sourceX = (x + (sx + 0.5) / supersample - transform.TranslateX) / transform.ScaleX;
                    double sourceY = (y + (sy + 0.5) / supersample - transform.TranslateY) / transform.ScaleY;
                    Sample(input, transform.Source.Width, transform.Source.Height, sourceX, sourceY,
                        ref blue, ref green, ref red, ref alpha);
                }
                byte outputAlpha = Byte(alpha * 255.0 / samples);
                if (outputAlpha == 0 || alpha <= 0) continue;
                int p = (y * 1024 + x) * 4;
                output[p] = Byte(blue / alpha); output[p + 1] = Byte(green / alpha);
                output[p + 2] = Byte(red / alpha); output[p + 3] = outputAlpha;
            }
            using (Bitmap bitmap = new Bitmap(1024, 2048, PixelFormat.Format32bppArgb)) {
                BitmapData locked = bitmap.LockBits(new Rectangle(0, 0, 1024, 2048), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                try { for (int y = 0; y < 2048; y++) Marshal.Copy(output, y * 1024 * 4, IntPtr.Add(locked.Scan0, y * locked.Stride), 1024 * 4); }
                finally { bitmap.UnlockBits(locked); }
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }
    }
}
'@
}

$plan = @(Get-Content -LiteralPath $planPath -Raw | ConvertFrom-Json)
if ($plan.Count -eq 0) { throw 'The plan must be a nonempty JSON array.' }
$transforms = [System.Collections.Generic.List[UDT3.NpcReferenceV3.Transform]]::new()
$destinationNames = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)

# Preflight the complete plan before creating or updating any output PNG.
foreach ($item in $plan) {
    $sourcePath = Get-AbsolutePath ([string]$item.source_path)
    if (-not (Test-Path -LiteralPath $sourcePath -PathType Leaf)) { throw "Source not found: $sourcePath" }
    if ((Test-InDirectory $sourcePath $outputDirectory) -or $sourcePath.Equals($outputDirectory, [System.StringComparison]::OrdinalIgnoreCase)) { throw 'A source cannot be inside OutputRoot.' }
    if ([System.IO.Path]::GetExtension($sourcePath) -ne '.png') { throw 'Source images must be PNG files.' }
    $relative = ([string]$item.output_relative).Replace('\', '/')
    if ([string]::IsNullOrWhiteSpace($relative) -or [System.IO.Path]::IsPathRooted($relative) -or $relative.Split('/') -contains '..' -or $relative.Split('/') -contains '.') {
        throw "Unsafe output_relative: $relative"
    }
    if ([System.IO.Path]::GetExtension($relative) -ne '.png') { throw 'output_relative must end in .png.' }
    $destination = Get-AbsolutePath (Join-Path $outputDirectory $relative.Replace('/', [System.IO.Path]::DirectorySeparatorChar))
    if (-not (Test-InDirectory $destination $outputDirectory)) { throw 'Output path escaped OutputRoot.' }
    if (-not $destinationNames.Add($destination)) { throw "Duplicate output path: $relative" }
    Assert-NoReparseParent $destination
    $crop = $null
    $cropInput = Get-OptionalProperty $item 'crop_rect' $null
    if ($null -ne $cropInput) {
        if (@($cropInput).Count -ne 4) { throw 'crop_rect must have exactly four integer values [x,y,width,height].' }
        foreach ($number in $cropInput) {
            if ([double]$number -ne [Math]::Floor([double]$number)) { throw 'crop_rect coordinates must be integers.' }
        }
        $crop = [int[]]$cropInput
    }
    $stats = [UDT3.NpcReferenceV3.Engine]::Analyze($sourcePath, $crop, 8)
    $defaultAnchor = $stats.CropX + ($stats.Left + $stats.Right) * 0.5
    $anchor = [double](Get-OptionalProperty $item 'anchor_x' $defaultAnchor)
    $ground = [double](Get-OptionalProperty $item 'ground_y' 1968)
    $transform = [UDT3.NpcReferenceV3.Engine]::Create($sourcePath, $relative, [string]$item.character,
        [string]$item.expression, $stats, [double]$item.scale_x, [double]$item.scale_y, $anchor, $ground)
    $transforms.Add($transform)
}

# Each character has the same global X/Y axes in every expression and variant.
$characterAxes = @{}
foreach ($transform in $transforms) {
    $characterKey = $transform.Character
    if ($characterAxes.ContainsKey($characterKey)) {
        $axes = $characterAxes[$characterKey]
        if ([Math]::Abs($transform.ScaleX - $axes[0]) -gt 1e-12 -or [Math]::Abs($transform.ScaleY - $axes[1]) -gt 1e-12) {
            throw "X/Y axes differ across expressions/variants for character: $characterKey"
        }
    } else { $characterAxes[$characterKey] = @($transform.ScaleX, $transform.ScaleY) }
}

if (-not (Test-Path -LiteralPath $outputDirectory)) { New-Item -ItemType Directory -Path $outputDirectory | Out-Null }
Write-Json $markerPath ([pscustomobject]@{ tool = 'UDT3-NPC-reference-v3'; output_root = $outputDirectory; plan_source = $planPath; canvas = @(1024, 2048) })
$results = @()
$completed = 0
foreach ($transform in $transforms) {
    $destination = Get-AbsolutePath (Join-Path $outputDirectory $transform.RelativePath.Replace('/', [System.IO.Path]::DirectorySeparatorChar))
    Assert-NoReparseParent $destination
    $parent = [System.IO.Path]::GetDirectoryName($destination)
    if (-not (Test-Path -LiteralPath $parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
    $temporary = $destination + '.writing-' + [Guid]::NewGuid().ToString('N') + '.png'
    try {
        [UDT3.NpcReferenceV3.Engine]::Render($transform, $temporary, $Supersample)
        $verified = [UDT3.NpcReferenceV3.Engine]::Analyze($temporary, $null, 8)
        $nonzero = [UDT3.NpcReferenceV3.Engine]::Analyze($temporary, $null, 1)
        if ($verified.SourceWidth -ne 1024 -or $verified.SourceHeight -ne 2048 -or $verified.MinAlpha -ne 0) { throw "Output size/transparency verification failed: $($transform.RelativePath)" }
        # Bilinear filtering can add a one-pixel fringe beyond the exact mapped support bounds.
        if ($verified.Left -lt 31 -or $verified.Right -gt 993 -or $verified.Top -lt 47 -or $verified.Bottom -gt 2001) { throw "Resampled significant-alpha bounds exceed the safe region: $($transform.RelativePath)" }
        Move-Item -LiteralPath $temporary -Destination $destination -Force:$Force
        $s = $transform.Source
        $sourceCropBBox = @($s.Left, $s.Top, $s.Right, $s.Bottom)
        $results += [pscustomobject]@{
            character = $transform.Character; expression = $transform.Expression; source_path = $transform.SourcePath
            output_relative = $transform.RelativePath; output_path = $destination
            source_size = @($s.SourceWidth, $s.SourceHeight); output_size = @(1024, 2048); output_mode = 'RGBA'
            crop_rect_xywh = @($s.CropX, $s.CropY, $s.Width, $s.Height)
            source_bbox_in_crop = $sourceCropBBox
            source_bbox_original = @(($s.CropX + $s.Left), ($s.CropY + $s.Top), ($s.CropX + $s.Right), ($s.CropY + $s.Bottom))
            scale_x = $transform.ScaleX; scale_y = $transform.ScaleY
            identical_xy_scale = ($transform.ScaleX -eq $transform.ScaleY); whole_character_global_transform = $true
            anchor_x_original = $transform.AnchorOriginalX; ground_y = $transform.GroundY
            translation_in_crop_coordinates = @($transform.TranslateX, $transform.TranslateY)
            affine_matrix_in_crop_coordinates = @(@($transform.ScaleX, 0, $transform.TranslateX), @(0, $transform.ScaleY, $transform.TranslateY))
            mapped_full_bounds_alpha8 = @($transform.Left, $transform.Top, $transform.Right, $transform.Bottom)
            output_bbox_alpha8 = @($verified.Left, $verified.Top, $verified.Right, $verified.Bottom)
            output_bbox_nonzero = @($nonzero.Left, $nonzero.Top, $nonzero.Right, $nonzero.Bottom)
            full_significant_bounds_fit = $true
            alpha_minmax = @($verified.MinAlpha, $verified.MaxAlpha)
            transparent_pixels = $verified.TransparentPixels; opaque_pixels = $verified.OpaquePixels
        }
    } finally {
        if (Test-Path -LiteralPath $temporary) { Remove-Item -LiteralPath $temporary }
    }
    $completed++
    Write-Progress -Activity 'Matching original NPC sprites to the reference' -Status $transform.RelativePath -PercentComplete (100 * $completed / $transforms.Count)
}
Write-Progress -Activity 'Matching original NPC sprites to the reference' -Completed
$manifestPath = Join-Path $outputDirectory 'reference_geometry_manifest.json'
Write-Json $manifestPath ([pscustomobject]@{
    tool = 'UDT3-NPC-reference-v3'; plan_source = $planPath; output_root = $outputDirectory; count = $results.Count
    canvas = @(1024, 2048); center_x = 512; default_ground_y = 1968
    support_alpha_threshold = 8; safe_bounds = @(32, 48, 992, 2000); supersample = $Supersample
    interpolation = 'premultiplied bilinear with2x2 subpixel sampling by default; separate inverse X/Y axes'
    anatomy_policy = 'one global diagonal affine across the whole original sprite; separate X/Y axes authorized by user reference; each axis constant across all expressions/variants per character; no local head/body warp'
    alpha_policy = 'original alpha resampled with the image; no background removal, component cleanup or alpha threshold editing'
    crop_policy = 'optional exact native [x,y,width,height] for source sheet cells; alpha bbox is used for placement and validation only'
    images = $results
})
Write-Output "Reference matched $($results.Count) original sprites to $outputDirectory"
Write-Output "Manifest: $manifestPath"
