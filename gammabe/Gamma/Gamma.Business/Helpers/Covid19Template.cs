using SelectPdf;
using Gamma.Business.Extensions;
using System;
using System.Globalization;
using System.IO;

namespace Gamma.Business.Helpers
{
    public class Covid19Template : HtmlTemplate
    {
        public string FirstName { get; set; }
        public string Name { get; set; }
        public string IdNumber { get; set; }
        public string LabCode { get; set; }
        public string Pathogene { get; set; }
        public string Result { get; set; }
        public DateTime TestTime { get; set; }
        public string LaboManager { get; set; }
        public string AttestationCode { get; set; }

        public string SampleCode { get; set; }
        public string MedicalTestTypeName { get; set; }
        public string CertificateLink { get; set; }

        public Covid19Template(string certificateLink)
        {
            CertificateLink = certificateLink;
        }

        public byte[] GetDataByFileName(string medicalTestName, string sampleCode)
        {
            SampleCode = sampleCode;
            MedicalTestTypeName = medicalTestName;
            string filePath = $"{_outputPath}\\{GetGeneratedFileName()}";
            return File.Exists(filePath) ? File.ReadAllBytes(filePath) : null;
        }

        public override byte[] GetData()
        {
            string filePath = $"{_outputPath}\\{GetGeneratedFileName()}";
            return File.Exists(filePath) ? File.ReadAllBytes(filePath) : GetPdf().Save();
        }

        public PdfDocument GetPdf()
        {
            ReplaceHtmlVariables();
            PdfDocument doc = GetConverter().ConvertHtmlString(_htmlString, $"{_templatePath}");
            string filePath = $"{_outputPath}\\{GetGeneratedFileName()}";
            doc.Save(filePath);
            return doc;
        }

        private HtmlToPdf GetConverter()
        {
            HtmlToPdf converter = new HtmlToPdf();
            converter.Options.PdfPageSize = PdfPageSize.A5;
            converter.Options.AutoFitWidth = HtmlToPdfPageFitMode.AutoFit;
            converter.Options.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit;
            converter.Options.MarginBottom = 0;
            converter.Options.MarginLeft = 0;
            converter.Options.MarginTop = 0;
            converter.Options.MarginRight = 0;
            converter.Options.PdfPageOrientation = PdfPageOrientation.Landscape;
            return converter;
        }


        public override string GetTemplateName()
        {
            return "Covid19Template";
        }

        public override string GetTemplateFolder()
        {
            return "Resources\\Certificates";
        }

        public override string GetGeneratedFileName()
        {
            return $"{MedicalTestTypeName}\\{SampleCode}.pdf";
        }

        protected override void ReplaceHtmlVariables()
        {
            CultureInfo cultureFr = new CultureInfo("fr-CA");
            CultureInfo cultureEn = new CultureInfo("en-CA");

            // TODO : Better way to do this.
            _htmlString = _htmlString.Replace("$$FirstName$$", FirstName);
            _htmlString = _htmlString.Replace("$$Name$$", Name);
            _htmlString = _htmlString.Replace("$$IdNumber$$", IdNumber);
            _htmlString = _htmlString.Replace("$$LabCode$$", LabCode);
            _htmlString = _htmlString.Replace("$$Pathogene$$", Pathogene);
            _htmlString = _htmlString.Replace("$$LaboManager$$", LaboManager);

            var sanitizedResult = Result.RemoveDiacritics().ToUpper();
            _htmlString = _htmlString.Replace("$$ResultFr$$", sanitizedResult);
            _htmlString = _htmlString.Replace("$$ResultEn$$", sanitizedResult.Equals("NEGATIF") ? "NEGATIVE" : "POSITIVE");

            _htmlString = _htmlString.Replace("$$DateFr1$$", TestTime.ToString("d MMMM yyyy", cultureFr).RemoveDiacritics().ToUpper());
            _htmlString = _htmlString.Replace("$$DateFr2$$", TestTime.ToString("d MMMM yyyy", cultureFr));
            _htmlString = _htmlString.Replace("$$DateEn$$", TestTime.ToString("MMMM d, yyyy", cultureEn).RemoveDiacritics().ToUpper());

            _htmlString = _htmlString.Replace("$$AttestationCode$$", QRCodeUtils.GetBase64QrCode(CertificateLink + AttestationCode));
        }
    }
}
