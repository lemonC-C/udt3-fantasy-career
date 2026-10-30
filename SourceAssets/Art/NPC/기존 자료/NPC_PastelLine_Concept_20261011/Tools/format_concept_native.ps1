# Native formatting/export only. Never calls AI or changes source geometry.
[CmdletBinding()]
param(
  [Parameter(Mandatory=$true)][string]$PlanJson,
  [Parameter(Mandatory=$true)][string]$OutputRoot,
  [string]$PreviewRoot,
  [switch]$ExportNormals,
  [switch]$ValidateOnly,
  [switch]$Force
)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$planPath=[IO.Path]::GetFullPath($PlanJson)
$plan=Get-Content -LiteralPath $planPath -Raw | ConvertFrom-Json
$sourcePath=[IO.Path]::GetFullPath([string]$plan.source_image)
$outDir=[IO.Path]::GetFullPath($OutputRoot).TrimEnd([char[]]'\/')
if (-not $PreviewRoot) { $PreviewRoot=[IO.Path]::GetDirectoryName($sourcePath) }
$previewDir=[IO.Path]::GetFullPath($PreviewRoot).TrimEnd([char[]]'\/')
if ($outDir -eq [IO.Path]::GetPathRoot($outDir).TrimEnd([char[]]'\/')) { throw 'Output cannot be filesystem root.' }
if ($sourcePath.StartsWith($outDir+'\',[StringComparison]::OrdinalIgnoreCase)) { throw 'Source cannot be inside output root.' }
if ((Get-FileHash -LiteralPath $sourcePath -Algorithm SHA256).Hash.ToLowerInvariant() -ne [string]$plan.source_sha256) { throw 'Concept source hash mismatch.' }
if (@($plan.characters).Count -ne 13 -or $plan.canvas[0] -ne 1024 -or $plan.canvas[1] -ne 2048) { throw 'Expected13-character1024x2048 export plan.' }
if ($plan.qa.label_alpha8_pixels_in_owned_spans -ne 0 -or $plan.qa.owned_pixels_overlap -ne 0) { throw 'Unsafe ownership plan.' }
$seen=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($c in $plan.characters) {
  $dest=[IO.Path]::GetFullPath((Join-Path $outDir ([string]$c.output_relative)))
  if (-not $dest.StartsWith($outDir+'\',[StringComparison]::OrdinalIgnoreCase) -or -not $seen.Add($dest)) { throw 'Unsafe or duplicate export destination.' }
  if ([double]$c.uniform_scale_xy -ne [double]$plan.common_uniform_scale_xy) { throw 'Every character must share the same uniform scale.' }
}
Add-Type -AssemblyName System.Drawing
$drawingDir=[IO.Path]::GetDirectoryName([Drawing.Bitmap].Assembly.Location)
$refs=@([Drawing.Bitmap].Assembly.Location,[Drawing.Rectangle].Assembly.Location)
$refs+=@(Get-ChildItem -LiteralPath $drawingDir -Filter 'System.Private.Windows*.dll' -File | Select-Object -ExpandProperty FullName)
if ($null -eq ('UDT3.PastelConceptFormat.Engine' -as [type])) {
Add-Type -ReferencedAssemblies ($refs | Select-Object -Unique) -TypeDefinition @'
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace UDT3.PastelConceptFormat {
 public sealed class Stats { public int[] Alpha8Box; public int MinAlpha,MaxAlpha,Width,Height; }
 public static class Engine {
  private static byte[] Read(string path,out int w,out int h) {
   using(Image original=Image.FromFile(path))
   using(Bitmap bitmap=new Bitmap(original.Width,original.Height,PixelFormat.Format32bppArgb)) {
    using(Graphics g=Graphics.FromImage(bitmap)) { g.CompositingMode=CompositingMode.SourceCopy;g.DrawImageUnscaled(original,0,0); }
    w=bitmap.Width;h=bitmap.Height;byte[] data=new byte[w*h*4];
    BitmapData bits=bitmap.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
    try { for(int y=0;y<h;y++) Marshal.Copy(IntPtr.Add(bits.Scan0,y*bits.Stride),data,y*w*4,w*4); }
    finally { bitmap.UnlockBits(bits); }return data;
   }
  }
  private static void Jpeg(Bitmap b,string path) {
   ImageCodecInfo codec=null;foreach(var c in ImageCodecInfo.GetImageEncoders()) if(c.FormatID==ImageFormat.Jpeg.Guid){codec=c;break;}
   if(codec==null)throw new InvalidOperationException("JPEG encoder unavailable.");
   using(EncoderParameters ep=new EncoderParameters(1)){ep.Param[0]=new EncoderParameter(System.Drawing.Imaging.Encoder.Quality,96L);b.Save(path,codec,ep);}
  }
  public static void SheetPreview(string source,string path,bool dark) {
   using(Image im=Image.FromFile(source))
   using(Bitmap b=new Bitmap(im.Width,im.Height,PixelFormat.Format24bppRgb))
   using(Graphics g=Graphics.FromImage(b)) {
    g.Clear(dark?Color.FromArgb(35,40,48):Color.White);
    g.CompositingMode=CompositingMode.SourceOver;g.DrawImageUnscaled(im,0,0);Jpeg(b,path);
   }
  }
  private static void Sample(byte[] source,byte[] owner,int w,int h,double x,double y,ref double sr,ref double sg,ref double sb,ref double sa) {
   x-=.5;y-=.5;int ix=(int)Math.Floor(x),iy=(int)Math.Floor(y);double fx=x-ix,fy=y-iy;
   for(int dy=0;dy<2;dy++)for(int dx=0;dx<2;dx++) {
    int px=ix+dx,py=iy+dy;if(px<0||py<0||px>=w||py>=h||owner[py*w+px]==0)continue;
    double weight=(dx==0?1-fx:fx)*(dy==0?1-fy:fy);int p=(py*w+px)*4;double aw=source[p+3]/255.0*weight;
    sa+=aw;sb+=source[p]*aw;sg+=source[p+1]*aw;sr+=source[p+2]*aw;
   }
  }
  private static byte Byte(double v){return (byte)Math.Max(0,Math.Min(255,Math.Round(v)));}
  public static Stats Export(string sourcePath,string destination,double scale,double tx,double ty,int[] spans) {
   if(!(scale>0)||Double.IsNaN(scale)||Double.IsInfinity(scale))throw new ArgumentException("Invalid common scale");
   int w,h;byte[] source=Read(sourcePath,out w,out h);byte[] owner=new byte[w*h];
   int l=w,t=h,r=0,b=0;
   if(spans.Length%3!=0)throw new ArgumentException("RLE requires y/start/end triples");
   for(int i=0;i<spans.Length;i+=3) {
    int y=spans[i],start=spans[i+1],end=spans[i+2];
    if(y<0||y>=h||start<0||end>w||start>=end)throw new ArgumentException("Invalid ownership span");
    for(int x=start;x<end;x++)owner[y*w+x]=1;
    l=Math.Min(l,start);t=Math.Min(t,y);r=Math.Max(r,end);b=Math.Max(b,y+1);
   }
   if(r<=l||b<=t)throw new ArgumentException("Empty ownership");
   if(tx+l*scale<30||tx+r*scale>994||ty+t*scale<46||ty+b*scale>2001)throw new ArgumentException("Complete source support leaves safe canvas");
   const int ow=1024,oh=2048;byte[] output=new byte[ow*oh*4];
   int x0=Math.Max(0,(int)Math.Floor(tx+(l-1)*scale)-2),x1=Math.Min(ow,(int)Math.Ceiling(tx+(r+1)*scale)+2);
   int y0=Math.Max(0,(int)Math.Floor(ty+(t-1)*scale)-2),y1=Math.Min(oh,(int)Math.Ceiling(ty+(b+1)*scale)+2);
   for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++) {
    double sr=0,sg=0,sb=0,sa=0;
    for(int iy=0;iy<2;iy++)for(int ix=0;ix<2;ix++)
     Sample(source,owner,w,h,(x+(ix+.5)/2-tx)/scale,(y+(iy+.5)/2-ty)/scale,ref sr,ref sg,ref sb,ref sa);
    byte a=Byte(sa*255/4);if(a==0||sa<=0)continue;int p=(y*ow+x)*4;
    output[p]=Byte(sb/sa);output[p+1]=Byte(sg/sa);output[p+2]=Byte(sr/sa);output[p+3]=a;
   }
   using(Bitmap bitmap=new Bitmap(ow,oh,PixelFormat.Format32bppArgb)) {
    BitmapData bits=bitmap.LockBits(new Rectangle(0,0,ow,oh),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
    try{for(int y=0;y<oh;y++)Marshal.Copy(output,y*ow*4,IntPtr.Add(bits.Scan0,y*bits.Stride),ow*4);}
    finally{bitmap.UnlockBits(bits);}bitmap.Save(destination,ImageFormat.Png);
   }
   Stats s=new Stats{Alpha8Box=new int[]{ow,oh,0,0},MinAlpha=255,MaxAlpha=0,Width=ow,Height=oh};
   for(int y=0;y<oh;y++)for(int x=0;x<ow;x++) {
    int a=output[(y*ow+x)*4+3];s.MinAlpha=Math.Min(s.MinAlpha,a);s.MaxAlpha=Math.Max(s.MaxAlpha,a);if(a<8)continue;
    s.Alpha8Box[0]=Math.Min(s.Alpha8Box[0],x);s.Alpha8Box[1]=Math.Min(s.Alpha8Box[1],y);s.Alpha8Box[2]=Math.Max(s.Alpha8Box[2],x+1);s.Alpha8Box[3]=Math.Max(s.Alpha8Box[3],y+1);
   }return s;
  }
  public static void ExportPreview(string root,string destination,bool dark) {
   string[] names={"Baruch","Benaya","Dido","Ethan","Gaio","Huram","Idro","Davida","Lydia","Martha","Phoebe","Rhoda","Yoanna"};
   const int pw=260,ph=520,ch=552;Color text=dark?Color.White:Color.FromArgb(25,29,35);
   using(Bitmap b=new Bitmap(pw*7,ch*2,PixelFormat.Format24bppRgb))
   using(Graphics g=Graphics.FromImage(b))
   using(Font font=new Font("Segoe UI",13,FontStyle.Regular,GraphicsUnit.Pixel))
   using(Brush brush=new SolidBrush(text)) {
    g.Clear(dark?Color.FromArgb(35,40,48):Color.White);
    g.CompositingMode=CompositingMode.SourceOver;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
    for(int i=0;i<names.Length;i++) {
     int x=(i%7)*pw,y=(i/7)*ch;g.DrawString(names[i],font,brush,x+6,y+6);
     using(Image im=Image.FromFile(Path.Combine(root,names[i],names[i]+"_01_Normal.png")))
      g.DrawImage(im,new Rectangle(x,y+28,pw,ph),new Rectangle(0,0,1024,2048),GraphicsUnit.Pixel);
    }Jpeg(b,destination);
   }
  }
 }
}
'@
}
if ($ValidateOnly) { Write-Output 'Plan paths, source SHA, scale consistency and native C# compilation validated; no bitmap outputs written.'; return }
[IO.Directory]::CreateDirectory($previewDir) | Out-Null
$stem=[IO.Path]::GetFileNameWithoutExtension($sourcePath)
foreach ($dark in @($false,$true)) {
  $suffix=if ($dark) {'Dark'} else {'White'}
  $dest=Join-Path $previewDir ($stem+'_'+$suffix+'.jpg')
  if ((Test-Path -LiteralPath $dest) -and -not $Force) { throw ('Preview exists; -Force required: '+$dest) }
  [UDT3.PastelConceptFormat.Engine]::SheetPreview($sourcePath,$dest,$dark)
}
if (-not $ExportNormals) { Write-Output 'Source-sheet white/dark JPEG previews ready.'; return }
$markerPath=Join-Path $outDir 'NATIVE_CONCEPT_EXPORT_INFO.json'
if (Test-Path -LiteralPath $outDir) {
  if (-not $Force -or -not (Test-Path -LiteralPath $markerPath)) { throw 'Existing export root requires its own marker and -Force.' }
  $marker=Get-Content -LiteralPath $markerPath -Raw | ConvertFrom-Json
  if ($marker.tool -ne 'UDT3-PastelLine-concept-format' -or $marker.output_root -ne $outDir) { throw 'Export output ownership mismatch.' }
}
[IO.Directory]::CreateDirectory($outDir) | Out-Null
$marker=[ordered]@{tool='UDT3-PastelLine-concept-format';output_root=$outDir;canvas=@(1024,2048);source_concept=$sourcePath;source_native_size=@(1536,1024);common_uniform_xy_scale=[double]$plan.common_uniform_scale_xy;formatting_creative_generation=$false;independent_native_ai_render_count=1;derived_game_png_count=13}
[IO.File]::WriteAllText($markerPath,($marker|ConvertTo-Json -Depth 8),[Text.UTF8Encoding]::new($false))
$records=[Collections.Generic.List[object]]::new()
foreach ($c in $plan.characters) {
  $dest=Join-Path $outDir ([string]$c.output_relative)
  [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($dest)) | Out-Null
  [int[]]$spans=@($c.owned_spans | ForEach-Object { [int]$_[0];[int]$_[1];[int]$_[2] })
  $s=[UDT3.PastelConceptFormat.Engine]::Export($sourcePath,$dest,[double]$c.uniform_scale_xy,[double]$c.translation_xy[0],[double]$c.translation_xy[1],$spans)
  $records.Add([ordered]@{character=[string]$c.character;kind=[string]$c.kind;expression='Normal';output_relative=[string]$c.output_relative;source_sheet=$sourcePath;source_sha256=[string]$plan.source_sha256;source_native_size=@(1536,1024);source_bbox_alpha8=$c.source_bbox_alpha8;source_crop_bbox=$c.source_crop_bbox;canvas=@($s.Width,$s.Height);scale_x=[double]$c.uniform_scale_xy;scale_y=[double]$c.uniform_scale_xy;translation_xy=$c.translation_xy;actual_alpha8_bbox=$s.Alpha8Box;actual_alpha_extrema=@($s.MinAlpha,$s.MaxAlpha);resampling='2x2 supersampled premultiplied-alpha bilinear';label_removal='Native RLE alpha ownership, no painted-pixel redrawing';resolution_disclosure=[string]$plan.resolution_disclosure;formatting_creative_generation=$false})
  Write-Output ('Exported '+$c.character+' '+$s.Width+'x'+$s.Height)
}
$metaDir=Join-Path $outDir 'Metadata'
[IO.Directory]::CreateDirectory($metaDir) | Out-Null
[IO.File]::WriteAllText((Join-Path $metaDir 'formatting_geometry_manifest.json'),($records.ToArray()|ConvertTo-Json -Depth 12),[Text.UTF8Encoding]::new($false))
Copy-Item -LiteralPath $planPath -Destination (Join-Path $metaDir 'final_concept_crop_ownership_plan.json') -Force
$gamePreviewDir=Join-Path $outDir 'Previews'
[IO.Directory]::CreateDirectory($gamePreviewDir) | Out-Null
foreach ($dark in @($false,$true)) {
 $suffix=if ($dark) {'Dark'} else {'White'}
 [UDT3.PastelConceptFormat.Engine]::ExportPreview($outDir,(Join-Path $gamePreviewDir ('All_Normal_'+$suffix+'.jpg')),$dark)
}
Write-Output ('13 Normal PNG exports and white/dark previews ready. One common uniform scale: '+$plan.common_uniform_scale_xy)
