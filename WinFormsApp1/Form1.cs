using MediaToolkit;
using MediaToolkit.Model;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;
using Syncfusion.Pdf.Parsing;
using System.Data;
using System.Diagnostics;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Upload_btn_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileInfo fi = new FileInfo(openFileDialog.FileName);
                var shell = new Shell32.Shell();
                var folder = shell.NameSpace(fi.DirectoryName);
                var item = folder.ParseName(fi.Name);
                string extension = fi.Extension;
                string filePath = openFileDialog.FileName;

                showMetaData.Text = $"FileName: {fi.Name} \r\n";
                showMetaData.Text += $"Location: {filePath} \r\n";
                showMetaData.Text += $"Extension: {extension} \r\n";
                showMetaData.Text += $"Size: {fi.Length} \r\n";
                showMetaData.Text += $"Directory Name: {fi.DirectoryName} \r\n";
                showMetaData.Text += $"Created: {fi.CreationTime} \r\n";
                showMetaData.Text += $"Modified: {fi.LastWriteTime} \r\n";
                showMetaData.Text += $"Last Accessed: {fi.LastAccessTime} \r\n";
                showMetaData.Text += $"Is Read-Only: {(fi.IsReadOnly ? "Yes" : "No")} \r\n";
                showMetaData.Text += $"Is Hidden: {((fi.Attributes & FileAttributes.Hidden) != 0 ? "Yes" : "No")} \r\n";

                if (extension == ".pdf")
                {
                    GetPdfMetaData(filePath);
                }
                else if(extension == ".mp3")
                {
                    GetMp3MetaData(filePath);
                }
                else if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                {
                    GetImageMetaData(filePath);
                }
                else if(extension == ".exe" || extension == ".dll")
                {
                    GetExeMetaData(filePath);
                }
                else if(extension == ".xlsx")
                {
                    GetXlsxMetaData(filePath);
                }
                else if(extension == ".mp4")
                {
                    GetMp4MetaData(filePath);
                }
                else if(extension == ".pptx")
                {
                    GetPptxMetaData(filePath);
                }
            }
        }

        public void GetPdfMetaData(string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            PdfLoadedDocument loadedDocument = new PdfLoadedDocument(fileStream);

            showMetaData.Text += $"Title: {loadedDocument.DocumentInformation.Title} \r\n";
            showMetaData.Text += $"Author: {loadedDocument.DocumentInformation.Author} \r\n";
            showMetaData.Text += $"Subject: {loadedDocument.DocumentInformation.Subject} \r\n";
            showMetaData.Text += $"Keywords: {loadedDocument.DocumentInformation.Keywords} \r\n";
            showMetaData.Text += $"Creator: {loadedDocument.DocumentInformation.Creator} \r\n";
            showMetaData.Text += $"Producer: {loadedDocument.DocumentInformation.Producer} \r\n";
            showMetaData.Text += $"Page Count: {loadedDocument.Pages.Count} \r\n";
        }

        public void GetMp3MetaData(string filePath)
        {
            var file = TagLib.File.Create(filePath);

            showMetaData.Text += $"Title: {file.Tag.Title} \r\n";
            showMetaData.Text += $"Album: {file.Tag.Album} \r\n";
            showMetaData.Text += $"Year: {file.Tag.Year} \r\n";
            showMetaData.Text += $"Track: {file.Tag.Track} \r\n";
            showMetaData.Text += $"Artist: {string.Join(",", file.Tag.Performers)} \r\n";
            showMetaData.Text += $"Genre: {string.Join(",", file.Tag.Genres)} \r\n";
            showMetaData.Text += $"Length: {file.Properties.Duration} \r\n";
            showMetaData.Text += $"Bit Rate: {file.Properties.AudioBitrate}kbps \r\n";
        }

        public void GetImageMetaData(string filePath)
        {
            Image image = Image.FromFile(filePath);
            var directories = ImageMetadataReader.ReadMetadata(filePath);

            var subIfd = directories.OfType<ExifSubIfdDirectory>().FirstOrDefault();

            var ifd0 = directories.OfType<ExifIfd0Directory>().FirstOrDefault();
            string cameraModel = ifd0?.GetDescription(ExifDirectoryBase.TagModel);

            string lensModel = subIfd?.GetDescription(ExifDirectoryBase.TagLensModel);

            string bitDepth = subIfd?.GetDescription(ExifDirectoryBase.TagBitsPerSample);

            showMetaData.Text += $"Dimensions: {image.Width} x {image.Height} \r\n";
            showMetaData.Text += $"Camera Model: " + (cameraModel ?? "N/A") + "\r\n";
            showMetaData.Text += $"Lens Model: " + (lensModel ?? "N/A") + "\r\n";
            showMetaData.Text += $"Bit Depth: " + (bitDepth != null ? $"{bitDepth} bits" : "N/A") + "\r\n";
        }

        public void GetExeMetaData(string filePath)
        {
            FileVersionInfo fileVersionInfo = FileVersionInfo.GetVersionInfo(filePath);

            showMetaData.Text += $"File Description: {fileVersionInfo.FileDescription}\r\n";
            showMetaData.Text += $"Type: Application \r\n";
            showMetaData.Text += $"File Version: {fileVersionInfo.FileVersion}\r\n";
            showMetaData.Text += $"Product Name: {fileVersionInfo.ProductName}\r\n";
            showMetaData.Text += $"Language: {fileVersionInfo.Language}\r\n";
            showMetaData.Text += $"Copyright: {fileVersionInfo.LegalCopyright}\r\n";
        }

        public void GetXlsxMetaData(string filePath)
        {

        }

        public void GetMp4MetaData(string filePath)
        {
            var file = TagLib.File.Create(filePath);

            var inputFile = new MediaFile { Filename = filePath };

            using (var engine = new Engine())
            {
                engine.GetMetadata(inputFile);
                var meta = inputFile.Metadata;
                showMetaData.Text += $"Length: {meta.Duration}\r\n";
                showMetaData.Text += $"Width: {meta.VideoData.FrameSize}\r\n";
                showMetaData.Text += $"Width: {meta.VideoData.BitRateKbs}\r\n";
                if (meta.AudioData != null)
                {
                    showMetaData.Text += $"Audio Bitrate: {meta.AudioData.BitRateKbs} kbps\r\n";
                }
                showMetaData.Text += $"FrameRate: {meta.VideoData.Fps}\r\n";
            }
            
        }

        public void GetPptxMetaData(string filePath)
        {

        }
    }
}
