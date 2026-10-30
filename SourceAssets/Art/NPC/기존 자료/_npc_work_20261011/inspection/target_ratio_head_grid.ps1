$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$artRoot='N:\개인\0게임개발\UDT3\Art\NPC'
$qaDir=Join-Path $artRoot '_npc_original_ratio_20261011\qa'
[IO.Directory]::CreateDirectory($qaDir) | Out-Null
$source=[Drawing.Image]::FromFile((Join-Path $artRoot 'NPC_SelectedRatio_HandHairFix_20261011\NPC_Normal_13_HandHairFixed.png'))
$font=[Drawing.Font]::new('Segoe UI',10)
$smallFont=[Drawing.Font]::new('Segoe UI',8)
$brush=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(25,25,25))
$gridPen=[Drawing.Pen]::new([Drawing.Color]::FromArgb(45,55,115,170),1)
$items=@(
 @('Baruch',65,85),@('Benaya',275,85),@('Dido',490,90),@('Ethan',700,80),
 @('Gaio',910,100),@('Huram',1130,80),@('Idro',1360,100),
 @('Davida',80,600),@('Lydia',305,595),@('Martha',535,660),
 @('Phoebe',745,605),@('Rhoda',962,630),@('Yoanna',1165,600)
)
$sets=@(@(0,1,2,3),@(4,5,6),@(7,8,9),@(10,11,12))
for($batch=0;$batch -lt $sets.Count;$batch++) {
 $indices=$sets[$batch]
 $bmp=[Drawing.Bitmap]::new(($indices.Count*500),500)
 $g=[Drawing.Graphics]::FromImage($bmp)
 $g.Clear([Drawing.Color]::FromArgb(245,244,240))
 $g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
 $g.PixelOffsetMode=[Drawing.Drawing2D.PixelOffsetMode]::Half
 for($j=0;$j -lt $indices.Count;$j++) {
  $item=$items[$indices[$j]]
  $baseX=$j*500+35;$baseY=50;$sourceX=[int]$item[1];$sourceY=[int]$item[2]
  $g.DrawString(($item[0]+' native X/Y grid'),$font,$brush,($j*500+6),5)
  $g.DrawImage($source,[Drawing.Rectangle]::new($baseX,$baseY,450,420),$sourceX,$sourceY,150,140,[Drawing.GraphicsUnit]::Pixel)
  for($dy=0;$dy -le 140;$dy+=10) {
   $py=$baseY+$dy*3
   $g.DrawLine($gridPen,$baseX,$py,($baseX+450),$py)
   $g.DrawString([string]($sourceY+$dy),$smallFont,$brush,($j*500),($py-7))
  }
  for($dx=0;$dx -le 150;$dx+=10) {
   $px=$baseX+$dx*3
   $g.DrawLine($gridPen,$px,$baseY,$px,($baseY+420))
   $g.DrawString([string]($sourceX+$dx),$smallFont,$brush,($px-10),30)
  }
 }
 $out=Join-Path $qaDir ('target_head_grid_'+[string]($batch+1)+'.jpg')
 $bmp.Save($out,[Drawing.Imaging.ImageFormat]::Jpeg)
 $g.Dispose();$bmp.Dispose()
 Write-Output $out
}
$source.Dispose();$font.Dispose();$smallFont.Dispose();$brush.Dispose();$gridPen.Dispose()
