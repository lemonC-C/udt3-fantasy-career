param(
  [Parameter(Mandatory=$true)][string]$PlanPath,
  [Parameter(Mandatory=$true)][string]$OutputDir
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$npcPlan = Get-Content -LiteralPath $PlanPath -Raw | ConvertFrom-Json
$npcSource = [System.Drawing.Bitmap]::new([string]$npcPlan.source_image)
$npcCanvas = [System.Drawing.Bitmap]::new([int]$npcPlan.width,[int]$npcPlan.height,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$npcGraphics = [System.Drawing.Graphics]::FromImage($npcCanvas)
$npcGraphics.Clear([System.Drawing.Color]::Transparent)
$npcGraphics.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceOver
$npcGraphics.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
$npcGraphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$npcGraphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$npcGraphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
$npcGraphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$npcFont = [System.Drawing.Font]::new('Segoe UI',18,[System.Drawing.FontStyle]::Regular,[System.Drawing.GraphicsUnit]::Pixel)
$npcBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(255,35,35,35))
$npcLayoutRecords = @()
foreach ($npcItem in $npcPlan.characters) {
  $npcBox = @($npcItem.source_bbox)
  $npcTarget = @($npcItem.approved_bbox)
  $npcBodyW = [double]$npcBox[2]-[double]$npcBox[0]
  $npcBodyH = [double]$npcBox[3]-[double]$npcBox[1]
  $npcTargetH = [double]$npcTarget[3]-[double]$npcTarget[1]
  if ($npcBodyW -le 0 -or $npcBodyH -le 0 -or $npcTargetH -le 0) { throw 'Invalid native bounding box.' }
  $npcScale = $npcTargetH/$npcBodyH
  $npcDrawW = $npcBodyW*$npcScale
  $npcDrawLeft = (([double]$npcTarget[0]+[double]$npcTarget[2])/2)-($npcDrawW/2)
  $npcDrawTop = [double]$npcTarget[1]
  if ($npcDrawLeft -lt 0 -or ($npcDrawLeft+$npcDrawW) -gt [double]$npcPlan.width) { throw ('Figure outside canvas: '+$npcItem.character) }
  if ($null -ne $npcItem.source_crop_bbox) { $npcCropBox = @($npcItem.source_crop_bbox) } else { $npcCropBox = $npcBox }
  $npcCropW = [int]$npcCropBox[2]-[int]$npcCropBox[0]
  $npcCropH = [int]$npcCropBox[3]-[int]$npcCropBox[1]
  if ($null -ne $npcItem.owned_spans) {
    $npcCrop = [System.Drawing.Bitmap]::new($npcCropW,$npcCropH,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $npcCropGraphics = [System.Drawing.Graphics]::FromImage($npcCrop)
    $npcCropGraphics.Clear([System.Drawing.Color]::Transparent)
    $npcCropGraphics.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
    $npcCropGraphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
    $npcCropGraphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::None
    $npcOwnershipPath = [System.Drawing.Drawing2D.GraphicsPath]::new([System.Drawing.Drawing2D.FillMode]::Winding)
    foreach ($npcSpan in $npcItem.owned_spans) {
      $npcOwnershipPath.AddRectangle([System.Drawing.Rectangle]::new([int]$npcSpan[1]-[int]$npcCropBox[0],[int]$npcSpan[0]-[int]$npcCropBox[1],[int]$npcSpan[2]-[int]$npcSpan[1],1))
    }
    $npcCropGraphics.SetClip($npcOwnershipPath,[System.Drawing.Drawing2D.CombineMode]::Replace)
    $npcCropGraphics.DrawImageUnscaled($npcSource,-[int]$npcCropBox[0],-[int]$npcCropBox[1])
    $npcOwnershipPath.Dispose()
    $npcCropGraphics.Dispose()
  } else { throw ('Missing exact component ownership spans: '+$npcItem.character) }
  $npcCropDestinationLeft = $npcDrawLeft+([double]$npcCropBox[0]-[double]$npcBox[0])*$npcScale
  $npcCropDestinationTop = $npcDrawTop+([double]$npcCropBox[1]-[double]$npcBox[1])*$npcScale
  $npcDestination = [System.Drawing.RectangleF]::new([single]$npcCropDestinationLeft,[single]$npcCropDestinationTop,[single]($npcCropW*$npcScale),[single]($npcCropH*$npcScale))
  $npcGraphics.DrawImage($npcCrop,$npcDestination)
  $npcNameSize = $npcGraphics.MeasureString([string]$npcItem.character,$npcFont)
  $npcNameX = (($npcDrawLeft+($npcDrawW/2))-($npcNameSize.Width/2))
  $npcNameY = $npcDrawTop-30
  $npcGraphics.DrawString([string]$npcItem.character,$npcFont,$npcBrush,[single]$npcNameX,[single]$npcNameY)
  $npcLayoutRecords += [PSCustomObject]@{character=$npcItem.character; source_bbox=$npcBox; approved_bbox=$npcTarget; uniform_scale=$npcScale; scale_x=$npcScale; scale_y=$npcScale; destination_bbox=@($npcDrawLeft,$npcDrawTop,($npcDrawLeft+$npcDrawW),($npcDrawTop+$npcTargetH))}
  $npcCrop.Dispose()
}
$npcPngPath = Join-Path $OutputDir 'NPC_CompactRatio_Normal_13_Final.png'
$npcCanvas.Save($npcPngPath,[System.Drawing.Imaging.ImageFormat]::Png)
$npcLight = [System.Drawing.Bitmap]::new($npcCanvas.Width,$npcCanvas.Height,[System.Drawing.Imaging.PixelFormat]::Format24bppRgb)
$npcLightGraphics = [System.Drawing.Graphics]::FromImage($npcLight)
$npcLightGraphics.Clear([System.Drawing.Color]::FromArgb(250,249,247))
$npcLightGraphics.DrawImageUnscaled($npcCanvas,0,0)
$npcJpgPath = Join-Path $OutputDir 'NPC_CompactRatio_Normal_13_Light.jpg'
$npcJpegEncoder = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object MimeType -eq 'image/jpeg'
$npcEncoderParameters = [System.Drawing.Imaging.EncoderParameters]::new(1)
$npcEncoderParameters.Param[0] = [System.Drawing.Imaging.EncoderParameter]::new([System.Drawing.Imaging.Encoder]::Quality,[long]95)
$npcLight.Save($npcJpgPath,$npcJpegEncoder,$npcEncoderParameters)
$npcLayoutReport = [PSCustomObject]@{canvas=@($npcCanvas.Width,$npcCanvas.Height); extraction_and_layout_only=$true; creative_edits='Built-in imagegen: restore original face and hair'; local_head_or_body_warp=$false; characters=$npcLayoutRecords; transparent_corner_alpha=$npcCanvas.GetPixel(0,0).A}
$npcLayoutReport | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $OutputDir 'final_layout_manifest.json') -Encoding utf8
$npcLightGraphics.Dispose()
$npcLight.Dispose()
$npcEncoderParameters.Dispose()
$npcFont.Dispose()
$npcBrush.Dispose()
$npcGraphics.Dispose()
$npcCanvas.Dispose()
$npcSource.Dispose()
[PSCustomObject]@{PNG=$npcPngPath; LightPreview=$npcJpgPath; CharacterCount=$npcLayoutRecords.Count} | ConvertTo-Json -Compress
