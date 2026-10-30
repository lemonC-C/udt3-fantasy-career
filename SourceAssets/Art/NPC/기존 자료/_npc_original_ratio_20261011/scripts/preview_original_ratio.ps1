# JPEG review sheets only. All PNG inputs are opened read-only and drawn at one common canvas scale.
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$OutputRoot, [switch]$NormalsOnly
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
if (-not [System.IO.Path]::IsPathRooted($OutputRoot)) { throw 'OutputRoot must be an absolute path.' }
$previewOutputDirectory = [System.IO.Path]::GetFullPath($OutputRoot).TrimEnd([char[]]"\/")
if (-not (Test-Path -LiteralPath $previewOutputDirectory -PathType Container)) { throw 'OutputRoot does not exist.' }

$previewSource = @'
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace UDT3.NpcOriginalRatioPreview {
    public static class Engine {
        private const int CanvasWidth = 1024, CanvasHeight = 2048;
        private const int PreviewWidth = 260, PreviewHeight = 520;
        private const int TitleHeight = 28, CellHeight = TitleHeight + PreviewHeight + 8;
        private const int GroundY = 1968;
        private static readonly string[] Male = { "Baruch", "Benaya", "Dido", "Ethan", "Gaio", "Huram", "Idro" };
        private static readonly string[] Female = { "Davida", "Lydia", "Martha", "Phoebe", "Rhoda", "Yoanna" };

        private static string[] CharacterOrder() {
            string[] names = new string[Male.Length + Female.Length];
            Array.Copy(Male, 0, names, 0, Male.Length);
            Array.Copy(Female, 0, names, Male.Length, Female.Length);
            return names;
        }
        private static string[] Pngs(string directory) {
            if (!Directory.Exists(directory)) throw new DirectoryNotFoundException(directory);
            string[] files = Directory.GetFiles(directory, "*.png", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            return files;
        }
        private static void Configure(Graphics graphics) {
            graphics.CompositingMode = CompositingMode.SourceOver;
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        }
        private static void Panel(Graphics graphics, string path, string title, int column, int row, bool dark) {
            int x = column * PreviewWidth, y = row * CellHeight;
            Color textColor = dark ? Color.FromArgb(241, 243, 247) : Color.FromArgb(25, 29, 35);
            Color guideColor = dark ? Color.FromArgb(92, 104, 124) : Color.FromArgb(167, 177, 190);
            using (Font titleFont = new Font("Segoe UI", 12, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush brush = new SolidBrush(textColor))
            using (Pen guide = new Pen(guideColor, 1)) {
                graphics.DrawString(title, titleFont, brush, x + 6, y + 6);
                guide.DashStyle = DashStyle.Dash;
                float baseline = y + TitleHeight + GroundY * PreviewHeight / (float)CanvasHeight;
                graphics.DrawLine(guide, x + 2, baseline, x + PreviewWidth - 2, baseline);
            }
            using (Image source = Image.FromFile(path)) {
                if (source.Width != CanvasWidth || source.Height != CanvasHeight)
                    throw new InvalidDataException("Preview input is not 1024x2048: " + path);
                // Always use the complete source canvas: no bounding-box fitting or per-character zoom.
                graphics.DrawImage(source, new Rectangle(x, y + TitleHeight, PreviewWidth, PreviewHeight),
                    new Rectangle(0, 0, CanvasWidth, CanvasHeight), GraphicsUnit.Pixel);
            }
        }
        private static void SaveJpeg(Bitmap bitmap, string path) {
            ImageCodecInfo jpeg = null;
            foreach (ImageCodecInfo codec in ImageCodecInfo.GetImageEncoders())
                if (codec.FormatID == ImageFormat.Jpeg.Guid) { jpeg = codec; break; }
            if (jpeg == null) throw new InvalidOperationException("JPEG encoder not found.");
            using (EncoderParameters parameters = new EncoderParameters(1)) {
                parameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 95L);
                bitmap.Save(path, jpeg, parameters);
            }
        }
        private static void Sheet(string[] paths, string[] labels, int columns, string destination, bool dark) {
            int rows = (paths.Length + columns - 1) / columns;
            using (Bitmap bitmap = new Bitmap(columns * PreviewWidth, rows * CellHeight, PixelFormat.Format24bppRgb))
            using (Graphics graphics = Graphics.FromImage(bitmap)) {
                graphics.Clear(dark ? Color.FromArgb(35, 40, 48) : Color.FromArgb(234, 232, 226));
                Configure(graphics);
                for (int index = 0; index < paths.Length; index++)
                    Panel(graphics, paths[index], labels[index], index % columns, index / columns, dark);
                SaveJpeg(bitmap, destination);
            }
        }
        public static string RunNormals(string root) {
            string[] names=CharacterOrder();
            string[] paths=new string[names.Length];
            for (int i=0;i<names.Length;i++) paths[i]=Path.Combine(root,names[i],names[i]+"_01_Normal.png");
            string dest=Path.Combine(root,"Previews"); Directory.CreateDirectory(dest);
            foreach(bool dark in new bool[]{false,true})
                Sheet(paths,names,7,Path.Combine(dest,"All_Normal_"+(dark?"Dark":"Light")+".jpg"),dark);
            return "Normal previews ready: "+dest;
        }
        public static string Run(string root) {
            string[] names = CharacterOrder();
            string[] normals = new string[names.Length], labels = new string[names.Length];
            int spriteCount = 0;
            string[] setDirectories = new string[names.Length + 1], setNames = new string[names.Length + 1];
            for (int index = 0; index < names.Length; index++) {
                string directory = Path.Combine(root, names[index]);
                string[] files = Pngs(directory);
                if (files.Length != 6) throw new InvalidDataException("Expected six sprites: " + directory);
                foreach (string path in files) {
                    using (Image source = Image.FromFile(path))
                        if (source.Width != CanvasWidth || source.Height != CanvasHeight)
                            throw new InvalidDataException("Wrong sprite dimensions: " + path);
                }
                normals[index] = Path.Combine(directory, names[index] + "_01_Normal.png");
                if (!File.Exists(normals[index])) throw new FileNotFoundException("Normal sprite missing.", normals[index]);
                labels[index] = names[index];
                setDirectories[index] = directory; setNames[index] = names[index]; spriteCount += files.Length;
            }
            string instrumentDirectory = Path.Combine(root, "Rhoda", "Instrument");
            string[] instrumentFiles = Pngs(instrumentDirectory);
            if (instrumentFiles.Length != 6) throw new InvalidDataException("Expected six Rhoda instrument sprites.");
            setDirectories[names.Length] = instrumentDirectory; setNames[names.Length] = "Rhoda_Instrument"; spriteCount += instrumentFiles.Length;
            if (spriteCount != 84) throw new InvalidDataException("Expected 84 source sprites.");
            string previewDirectory = Path.Combine(root, "Previews");
            Directory.CreateDirectory(previewDirectory);
            foreach (bool dark in new bool[] { false, true }) {
                string suffix = dark ? "Dark" : "Light";
                Sheet(normals, labels, 7, Path.Combine(previewDirectory, "All_Normal_" + suffix + ".jpg"), dark);
                for (int index = 0; index < setDirectories.Length; index++) {
                    string[] paths = Pngs(setDirectories[index]);
                    string[] titles = new string[paths.Length];
                    for (int sprite = 0; sprite < paths.Length; sprite++) titles[sprite] = Path.GetFileNameWithoutExtension(paths[sprite]);
                    Sheet(paths, titles, 3, Path.Combine(previewDirectory, setNames[index] + "_Expressions_" + suffix + ".jpg"), dark);
                }
            }
            return "Preview sheets: 30 JPEGs, 84 unchanged PNG inputs, full-canvas scale 260/1024, baseline guide y=1968. Output: " + previewDirectory;
        }
    }
}
'@

Add-Type -AssemblyName System.Drawing
if ($null -eq ('UDT3.NpcOriginalRatioPreview.Engine' -as [type])) {
    $previewDrawingDirectory = [System.IO.Path]::GetDirectoryName([System.Drawing.Bitmap].Assembly.Location)
    $previewDrawingReferences = @([System.Drawing.Bitmap].Assembly.Location, [System.Drawing.Rectangle].Assembly.Location)
    $previewDrawingReferences += @(Get-ChildItem -LiteralPath $previewDrawingDirectory -Filter 'System.Private.Windows*.dll' -File | Select-Object -ExpandProperty FullName)
    $previewDrawingReferences = $previewDrawingReferences | Select-Object -Unique
    Add-Type -ReferencedAssemblies $previewDrawingReferences -TypeDefinition $previewSource
}
if ($NormalsOnly) { [UDT3.NpcOriginalRatioPreview.Engine]::RunNormals($previewOutputDirectory) }
else { [UDT3.NpcOriginalRatioPreview.Engine]::Run($previewOutputDirectory) }
