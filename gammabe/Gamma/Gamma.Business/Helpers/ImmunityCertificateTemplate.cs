using SelectPdf;
using System;
using System.IO;

namespace Gamma.Business.Helpers
{
    public class ImmunityCertificateTemplate : HtmlTemplate
    {
        public string FirstName { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public string ProfileCode { get; set; }
        public string Pathogene { get; set; }
        public DateTime ImmunityDate { get; set; }
        public string VaccineName { get; set; }
        public string ManufacturerName { get; set; }
        public string AttestationCode { get; set; }
        public string CertificateLink { get; set; }

        public ImmunityCertificateTemplate(string certificateLink)
        {
            CertificateLink = certificateLink;
        }

        public byte[] GetDataByFileName(string vaccineName, string attestationCode)
        {
            VaccineName = vaccineName;
            AttestationCode = attestationCode;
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
            return "ImmunityCertificateTemplate";
        }

        public override string GetTemplateFolder()
        {
            return "Resources\\Certificates";
        }

        public override string GetGeneratedFileName()
        {
            return $"{VaccineName}\\{AttestationCode}.pdf";
        }

        protected override void ReplaceHtmlVariables()
        {
            _htmlString = _htmlString.Replace("$$PathogenName$$", Pathogene);
            _htmlString = _htmlString.Replace("$$Date$$", ImmunityDate.ToString("dd/MM/yyyy"));
            _htmlString = _htmlString.Replace("$$FirstName$$", FirstName);
            _htmlString = _htmlString.Replace("$$Name$$", Name);
            _htmlString = _htmlString.Replace("$$BirthDate$$", BirthDate.ToString("dd/MM/yyyy"));
            _htmlString = _htmlString.Replace("$$PatientNumber$$", ProfileCode);
            _htmlString = _htmlString.Replace("$$VaccineName$$", VaccineName);
            _htmlString = _htmlString.Replace("$$ManufacturerName$$", ManufacturerName);

            _htmlString = _htmlString.Replace("$$AttestationCode$$", AttestationCode);
            _htmlString = _htmlString.Replace("$$QRCode$$", QRCodeUtils.GetBase64QrCode(CertificateLink + AttestationCode));
        }
    }
}
