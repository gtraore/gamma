using SelectPdf;
using Gamma.Business.Extensions;
using System;
using System.Globalization;
using System.IO;

namespace Gamma.Business.Helpers
{
    public class ClientSampleTemplate : HtmlTemplate
    {
        public string FirstName { get; set; }
        public string Name { get; set; }
        public string Samplecode { get; set; }
        public string ServiceName { get; set; }
        public string ProfileCode { get; set; }
        public string LocationName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Test1 { get; set; }
        public string Test2 { get; set; }
        public string Test3 { get; set; }

        public override byte[] GetData()
        {
            string filePath = $"{_outputPath}\\{GetGeneratedFileName()}";
            return File.Exists(filePath) ? File.ReadAllBytes(filePath) : GetPdf().Save();
        }

        public PdfDocument GetPdf()
        {
            ReplaceHtmlVariables();

            PdfDocument doc = GetConverter().ConvertHtmlString(_htmlString, _templatePath);
            string filePath = $"{_outputPath}\\{GetGeneratedFileName()}";
            doc.Save(filePath);
            return doc;
        }

        private HtmlToPdf GetConverter()
        {
            HtmlToPdf converter = new HtmlToPdf();
            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
            converter.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
            converter.Options.MarginBottom = 0;
            converter.Options.MarginLeft = 0;
            converter.Options.MarginTop = 0;
            converter.Options.MarginRight = 0;
            converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
            return converter;
        }

        public override string GetTemplateName()
        {
            return "ClientSampleTemplate";
        }

        public override string GetTemplateFolder()
        {
            return "Resources\\Sheets";
        }

        public override string GetGeneratedFileName()
        {
            return $"{ServiceName}\\{AppointmentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}-{FirstName}-{Name}.pdf";
        }

        protected override void ReplaceHtmlVariables()
        {
            // TODO : Better way to do this.
            _htmlString = _htmlString.Replace("$$FirstName$$", FirstName);
            _htmlString = _htmlString.Replace("$$Name$$", Name);
            _htmlString = _htmlString.Replace("$$ServiceName$$", ServiceName);
            _htmlString = _htmlString.Replace("$$ProfileCode$$", ProfileCode);
            _htmlString = _htmlString.Replace("$$Phone$$", Phone);
            _htmlString = _htmlString.Replace("$$BirthDate$$", BirthDate.ToString("dd/MM/yyyy"));
            _htmlString = _htmlString.Replace("$$Age$$", $"{BirthDate.ToAge()} ans");
            _htmlString = _htmlString.Replace("$$Email$$", Email);
            _htmlString = _htmlString.Replace("$$LocationName$$", LocationName);
            _htmlString = _htmlString.Replace("$$AppointmentDate$$", AppointmentDate.ToString("dd/MM/yyyy - H:m"));
            _htmlString = _htmlString.Replace("$$Test1$$", Test1);
            _htmlString = _htmlString.Replace("$$Test2$$", Test2);
            _htmlString = _htmlString.Replace("$$Test3$$", Test3);
            _htmlString = _htmlString.Replace("$$QRCode$$", QRCodeUtils.GetBase64QrCode(ProfileCode));
        }

    }
}
