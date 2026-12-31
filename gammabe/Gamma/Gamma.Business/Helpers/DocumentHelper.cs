using SelectPdf;
using Gamma.Data.Entities;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using Gamma.Data.Entities.Enums;

namespace Gamma.Business.Helpers
{
    public class DocumentHelper
    {
        public static bool GenerateCertificate(Covid19Template template, string certificatePath)
        {
            template.SetTemplatePath(AppDomain.CurrentDomain.BaseDirectory);
            template.SetOutputPath(certificatePath + "\\");
            template.GetPdf();
            return true;
        }

        public static bool GenerateCertificate(ImmunityCertificateTemplate template, string certificatePath)
        {
            template.SetTemplatePath(AppDomain.CurrentDomain.BaseDirectory);
            template.SetOutputPath(certificatePath + "\\");
            template.GetPdf();
            return true;
        }

        public static byte[] GetCovidCertificateData(string testTypeName, string sampleCode, string certificatePath, string certificateLink)
        {
            var template = new Covid19Template(certificateLink);
            template.SetOutputPath(certificatePath + "\\");
            return template.GetDataByFileName(testTypeName, sampleCode);
        }

        public static PdfDocument GenerateSheet(ClientSampleTemplate template, string sheetPath)
        {
            template.SetTemplatePath(AppDomain.CurrentDomain.BaseDirectory);
            template.SetOutputPath(sheetPath + "\\");
            return template.GetPdf();
        }

        public static PdfDocument GenerateSheet(ClientAppointmentTemplate template, string sheetPath)
        {
            template.SetTemplatePath(AppDomain.CurrentDomain.BaseDirectory);
            template.SetOutputPath(sheetPath + "\\");
            return template.GetPdf();
        }

        public static PdfDocument Concatenate(List<PdfDocument> docs)
        {
            PdfDocument pdf = new PdfDocument();
            foreach (PdfDocument doc in docs)
            {
                pdf.Append(doc);
            }
            return pdf;
        }

        public static async Task<string> UploadPhoto(IFormFile file, PhotoType type, string link)
        {
            string ext = "";

            if (file.ContentType == "image/jpeg")
            {
                ext = ".jpg";
            }
            else if (file.ContentType == "image/png")
            {
                ext = ".png";
            }
            else if (file.ContentType == "image/gif")
            {
                ext = ".gif";
            }
            else if (file.ContentType == "image/bmp")
            {
                ext = ".bmp";
            }

            var fileName = DateTime.UtcNow.ToString("yyyyMMddHHmmssffff") + ext;

            string path = Path.Combine(Directory.GetCurrentDirectory(), @"Images");

            switch (type)
            {
                case PhotoType.Provider:
                    path += "\\Provider";
                    link += "Provider/";
                    break;

                case PhotoType.Ingredient:
                    path += "\\Ingredient";
                    link += "Ingredient/";
                    break;

                case PhotoType.Dish:
                    path += "\\Dish";
                    link += "Dish/";
                    break;

                case PhotoType.Product:
                    path += "\\Product";
                    link += "Product/";
                    break;

                case PhotoType.Tool:
                    path += "\\Tool";
                    link += "Tool/";
                    break;
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            if (file.Length > 0)
            {
                var filePath = Path.Combine(path, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
            }

            var fileLink = link + fileName;

            return fileLink;
        }
    }
}
