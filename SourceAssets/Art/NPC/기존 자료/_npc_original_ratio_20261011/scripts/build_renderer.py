"""Build a native System.Drawing geometric resampler; this script edits code only."""
from pathlib import Path

ROOT = Path(r'N:\개인\0게임개발\UDT3\Art\NPC')
old = (ROOT / '_npc_work_20261011/scripts/conform_sprites.ps1').read_text(encoding='utf-8-sig')
code = old.split("-TypeDefinition @'", 1)[1].split("'@", 1)[0]
code = code.replace('namespace UDT3.NpcConform', 'namespace UDT3.NpcOriginalRatio')
code = code.replace('public int Width, Height, Left, Top, Right, Bottom;', 'public int Width, Height, Left, Top, Right, Bottom; public int[] Crop;')
code = code.replace('public int TargetWidth = 512, TargetCanvasHeight = 1024, FeetBaseline = 984;', 'public int TargetWidth = 1024, TargetCanvasHeight = 2048, FeetBaseline = 1968;')
code = code.replace('public double FaceWidth, FaceCenterX, CrownY, ChinY, NeckY;', 'public double FaceWidth, FaceCenterX, CrownY, ChinY, NeckY, HeadUniformEndY, BodyBlendEndY;')
warp_start = code.index('        public double Y(double sourceY)')
warp_end = code.index('    public static class Engine', warp_start)
warp_methods = code[warp_start:warp_end].replace('ChinY', 'HeadUniformEndY').replace('NeckY', 'BodyBlendEndY')
code = code[:warp_start] + warp_methods + code[warp_end:]
code = code.replace('private static byte[] ReadPixels(string path, out int width, out int height)', 'private static byte[] ReadPixels(string path, int[] crop, out int width, out int height)')
code = code.replace('return result;\n                } finally', '''if (crop != null) {
                        if (crop.Length != 4 || crop[0] < 0 || crop[1] < 0 || crop[2] < 1 || crop[3] < 1 || crop[0]+crop[2] > width || crop[1]+crop[3] > height) throw new ArgumentException("Invalid source crop.");
                        byte[] cropped = new byte[crop[2]*crop[3]*4];
                        for (int row=0; row<crop[3]; row++) Buffer.BlockCopy(result, ((row+crop[1])*width+crop[0])*4, cropped, row*crop[2]*4, crop[2]*4);
                        width=crop[2]; height=crop[3]; return cropped;
                    }
                    return result;
                } finally''')
code = code.replace('public static Stats Analyze(string path, int geometryAlpha)', 'public static Stats Analyze(string path, int[] crop, int geometryAlpha)')
code = code.replace('ReadPixels(path, out width, out height)', 'ReadPixels(path, crop, out width, out height)')
code = code.replace('Path = path, Width = width', 'Path = path, Crop = crop, Width = width')
code = code.replace('ReadPixels(w.Source.Path, out sourceWidth, out sourceHeight)', 'ReadPixels(w.Source.Path, w.Source.Crop, out sourceWidth, out sourceHeight)')
start = code.index('        public static Warp CreateWarp(')
end = code.index('        private static void Sample(', start)
code = code[:start] + '''        public static Warp CreateWarp(Stats source, string relativePath, string character,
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
''' + code[end:]

prefix = r'''# Original-source pixels only. Uniform head transform, continuous collar blend, compressed body.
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
'''
suffix = r''''@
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
'''
dest = ROOT / '_npc_original_ratio_20261011/scripts/render_original_ratio.ps1'
dest.write_text(prefix + code + suffix, encoding='utf-8-sig')
print(dest)
