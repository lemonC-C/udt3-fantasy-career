# Original-source pixels only. Uniform head transform, continuous collar blend, compressed body.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$PlanJson,
      [Parameter(Mandatory=$true)][string]$OutputRoot,
      [switch]$NormalsOnly, [switch]$Force)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$planPath=[System.IO.Path]::GetFullPath($PlanJson)
$outDir=[System.IO.Path]::GetFullPath($OutputRoot).TrimEnd([char[]]'\/')
if ($outDir -eq [System.IO.Path]::GetPathRoot($outDir).TrimEnd([char[]]'\/')) { throw 'Output cannot be a filesystem root.' }
$markerPath=Join-Path $outDir 'NPC_ORIGINAL_RATIO_OUTPUT_INFO.json'
if (Test-Path -LiteralPath $outDir) {
  if (-not $Force -or -not (Test-Path -LiteralPath $markerPath)) { throw 'Existing output requires its own marker and -Force.' }
  $marker=Get-Content -LiteralPath $markerPath -Raw | ConvertFrom-Json
  if ($marker.tool -ne 'UDT3-NPC-original-ratio' -or $marker.output_root -ne $outDir) { throw 'Output ownership mismatch.' }
}
Add-Type -AssemblyName System.Drawing
$drawingDir=[System.IO.Path]::GetDirectoryName([System.Drawing.Bitmap].Assembly.Location)
$refs=@([System.Drawing.Bitmap].Assembly.Location,[System.Drawing.Rectangle].Assembly.Location)
$refs+=@(Get-ChildItem -LiteralPath $drawingDir -Filter 'System.Private.Windows*.dll' -File | Select-Object -ExpandProperty FullName)
Add-Type -ReferencedAssemblies ($refs | Select-Object -Unique) -TypeDefinition @'

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace UDT3.NpcOriginalRatio {
    public sealed class Stats {
        public string Path;
        public int Width, Height, Left, Top, Right, Bottom; public int[] Crop;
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
        public double FaceWidth, FaceCenterX, CrownY, ChinY, NeckY, HeadUniformEndY, BodyBlendEndY;
        public double TargetFaceWidth, TargetHeight, TargetTop;
        public double HeadScale, BodyScaleY, BodyScaleX, BodyWidthFactor = 1;
        public double NativeRelativeScale, XOffset, ExtentLeft, ExtentRight;
        public int TargetWidth = 1024, TargetCanvasHeight = 2048, FeetBaseline = 1968;

        public double Y(double sourceY) {
            double headEnd = Source.Top + (HeadUniformEndY - Source.Top);
            double headLength = headEnd - Source.Top;
            if (sourceY <= HeadUniformEndY) return TargetTop + (sourceY - Source.Top) * HeadScale;
            double band = BodyBlendEndY - HeadUniformEndY;
            double headBottom = TargetTop + headLength * HeadScale;
            if (sourceY < BodyBlendEndY) {
                double u = (sourceY - HeadUniformEndY) / band;
                return headBottom + HeadScale * band * u +
                    (BodyScaleY - HeadScale) * band * (u * u * u - 0.5 * u * u * u * u);
            }
            return headBottom + band * (HeadScale + BodyScaleY) * 0.5 + (sourceY - BodyBlendEndY) * BodyScaleY;
        }
        public double InverseY(double targetY) {
            double headBottom = Y(HeadUniformEndY), neckBottom = Y(BodyBlendEndY);
            if (targetY <= headBottom) return Source.Top + (targetY - TargetTop) / HeadScale;
            if (targetY >= neckBottom) return BodyBlendEndY + (targetY - neckBottom) / BodyScaleY;
            double lo = HeadUniformEndY, hi = BodyBlendEndY;
            for (int i = 0; i < 32; i++) {
                double mid = (lo + hi) * 0.5;
                if (Y(mid) < targetY) lo = mid; else hi = mid;
            }
            return (lo + hi) * 0.5;
        }
        public double XScale(double sourceY, double widthFactor) {
            double bodyScale = BodyScaleX * widthFactor;
            if (sourceY <= HeadUniformEndY) return HeadScale;
            if (sourceY >= BodyBlendEndY) return bodyScale;
            double u = (sourceY - HeadUniformEndY) / (BodyBlendEndY - HeadUniformEndY);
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
        private static byte[] ReadPixels(string path, int[] crop, out int width, out int height) {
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
                    if (crop != null) {
                        if (crop.Length != 4 || crop[0] < 0 || crop[1] < 0 || crop[2] < 1 || crop[3] < 1 || crop[0]+crop[2] > width || crop[1]+crop[3] > height) throw new ArgumentException("Invalid source crop.");
                        byte[] cropped = new byte[crop[2]*crop[3]*4];
                        for (int row=0; row<crop[3]; row++) Buffer.BlockCopy(result, ((row+crop[1])*width+crop[0])*4, cropped, row*crop[2]*4, crop[2]*4);
                        width=crop[2]; height=crop[3]; return cropped;
                    }
                    return result;
                } finally { bitmap.UnlockBits(locked); }
            }
        }
        public static Stats Analyze(string path, int[] crop, int geometryAlpha) {
            int width, height;
            byte[] data = ReadPixels(path, crop, out width, out height);
            Stats s = new Stats { Path = path, Crop = crop, Width = width, Height = height, Left = width, Top = height,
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
            double faceCenterX, double crownY, double chinY, double neckY, double headUniformEndY, double bodyBlendEndY,
            double targetHeadHeight, double targetStature, double bodyScaleX, double nativeScale, string method) {
            if (faceCenterX < 0 || faceCenterX >= source.Width || crownY >= chinY || headUniformEndY < chinY || headUniformEndY >= bodyBlendEndY || bodyBlendEndY >= source.Bottom)
                throw new ArgumentException("Invalid source head landmarks: " + relativePath);
            Warp w = new Warp { Source = source, RelativePath = relativePath, Character = character,
                FaceCenterX = faceCenterX, CrownY = crownY, ChinY = chinY, NeckY = neckY,
                HeadUniformEndY = headUniformEndY, BodyBlendEndY = bodyBlendEndY,
                TargetFaceWidth = targetHeadHeight, TargetHeight = targetStature,
                NativeRelativeScale = nativeScale, LandmarkMethod = method };
            w.HeadScale = targetHeadHeight / (chinY - crownY);
            // Crown and feet determine stature. Props above the crown remain in the canvas.
            w.TargetTop = w.FeetBaseline - targetStature + (source.Top - crownY) * w.HeadScale;
            double band = bodyBlendEndY - headUniformEndY;
            double remainingSource = source.Bottom - bodyBlendEndY + band * 0.5;
            w.BodyScaleY = (targetStature - w.HeadScale * (headUniformEndY - crownY + band * 0.5)) / remainingSource;
            w.BodyScaleX = bodyScaleX;
            if (w.BodyScaleY <= 0 || w.BodyScaleX <= 0) throw new ArgumentException("Invalid body scale: " + relativePath);
            w.SetBodyWidthFactor(1);
            if (w.XOffset+w.ExtentLeft < 31 || w.XOffset+w.ExtentRight > 993 || w.Y(source.Top) < 47 || w.Y(source.Bottom) > 2000)
                throw new ArgumentException("Visible original silhouette would leave safe canvas: " + relativePath);
            return w;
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
            byte[] source = ReadPixels(w.Source.Path, w.Source.Crop, out sourceWidth, out sourceHeight);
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
$items=@(Get-Content -LiteralPath $planPath -Raw | ConvertFrom-Json)
if ($NormalsOnly) { $items=@($items | Where-Object { $_.expression -eq 'Normal' -and $_.variant -eq 'Base' }) }
$warps=[System.Collections.Generic.List[UDT3.NpcOriginalRatio.Warp]]::new()
$destinations=[System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
foreach ($item in $items) {
  $source=[System.IO.Path]::GetFullPath([string]$item.source_path)
  if ($source.StartsWith($outDir+'\',[System.StringComparison]::OrdinalIgnoreCase)) { throw 'Original source cannot be inside output.' }
  $relative=([string]$item.output_relative).Replace('\','/')
  $destination=[System.IO.Path]::GetFullPath((Join-Path $outDir $relative))
  if (-not $destination.StartsWith($outDir+'\',[System.StringComparison]::OrdinalIgnoreCase) -or -not $destinations.Add($destination)) { throw 'Unsafe or duplicate output path.' }
  $actualHash=(Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash.ToLowerInvariant()
  if ($actualHash -ne $item.source_sha256) { throw ('Original source hash changed: '+$source) }
  $s=[UDT3.NpcOriginalRatio.Engine]::Analyze($source,[int[]]$item.crop_rect,8)
  $w=[UDT3.NpcOriginalRatio.Engine]::CreateWarp($s,$relative,[string]$item.character,
     [double]$item.face_center_x,[double]$item.crown_y,[double]$item.chin_y,[double]$item.neck_y,
     [double]$item.head_uniform_end_y,[double]$item.body_blend_end_y,
     [double]$item.target_head_height,[double]$item.target_stature,[double]$item.body_scale_x,
     [double]$item.native_relative_scale,[string]$item.landmark_method)
  $warps.Add($w)
}
[System.IO.Directory]::CreateDirectory($outDir) | Out-Null
$marker=[ordered]@{tool='UDT3-NPC-original-ratio';output_root=$outDir;canvas=@(1024,2048);ground_y=1968;creative_generation=$false}
[System.IO.File]::WriteAllText($markerPath,($marker | ConvertTo-Json -Depth 8),[System.Text.UTF8Encoding]::new($false))
$records=[System.Collections.Generic.List[object]]::new()
$index=0
foreach ($w in $warps) {
  $dest=Join-Path $outDir $w.RelativePath
  [System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($dest)) | Out-Null
  $temp=$dest+'.writing-'+[guid]::NewGuid().ToString('N')+'.png'
  try {
    [UDT3.NpcOriginalRatio.Engine]::Render($w,$temp,2)
    Move-Item -LiteralPath $temp -Destination $dest -Force
  } finally { if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp } }
  $records.Add([ordered]@{
    output_relative=$w.RelativePath;character=$w.Character;source_path=$w.Source.Path;crop_rect=$w.Source.Crop;
    source_bbox=@($w.Source.Left,$w.Source.Top,$w.Source.Right,$w.Source.Bottom);
    crown_y=$w.CrownY;chin_y=$w.ChinY;neck_y=$w.NeckY;face_center_x=$w.FaceCenterX;
    head_uniform_end_y=$w.HeadUniformEndY;body_blend_end_y=$w.BodyBlendEndY;
    target_stature=$w.TargetHeight;target_head_height=$w.TargetFaceWidth;head_scale=$w.HeadScale;
    body_scale_x=$w.BodyScaleX;body_scale_y=$w.BodyScaleY;target_top=$w.TargetTop;x_offset=$w.XOffset;
    target_bbox=@(($w.XOffset+$w.ExtentLeft),$w.Y($w.Source.Top),($w.XOffset+$w.ExtentRight),$w.Y($w.Source.Bottom));
    target_crown_y=$w.Y($w.CrownY);target_chin_y=$w.Y($w.ChinY);landmark_method=$w.LandmarkMethod;
    resampling='2x2 supersampled premultiplied-alpha bilinear';creative_generation=$false
  })
  $index++
  Write-Output ('Rendered '+$index+'/'+$warps.Count+' '+$w.RelativePath)
}
$metaDir=Join-Path $outDir 'Metadata'
[System.IO.Directory]::CreateDirectory($metaDir) | Out-Null
$manifestName=if ($NormalsOnly) {'normal_geometry_manifest.json'} else {'geometry_manifest.json'}
[System.IO.File]::WriteAllText((Join-Path $metaDir $manifestName),($records.ToArray() | ConvertTo-Json -Depth 12),[System.Text.UTF8Encoding]::new($false))
