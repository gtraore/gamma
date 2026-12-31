using QRCoder;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace Gamma.Business.Helpers
{
    public class QRCodeUtils
    {
        private static readonly Random random = new Random();
        private static readonly string numerical = "0123456789";
        private static readonly string alphaNumerical = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string GenerateProfilCode(string name, string lastname)
        {
            var result = new string(
                  Enumerable.Repeat(numerical, 4)
                  .Select(s => s[random.Next(s.Length)])
                  .ToArray());
            return $"PROFIL-{name.ToUpper().First()}{lastname.ToUpper().First()}{result}";
        }

        public static string GenerateSampleCode()
        {
            var result = new string(
                  Enumerable.Repeat(alphaNumerical, 6)
                  .Select(s => s[random.Next(s.Length)])
                  .ToArray());
            return $"ECHANT-{result}";
        }

        public static string GenerateResultCode()
        {
            var result = new string(
                  Enumerable.Repeat(alphaNumerical, 6)
                  .Select(s => s[random.Next(s.Length)])
                  .ToArray());
            return $"RESULT-{result}";
        }

        public static string GetBase64QrCode(string data)
        {

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            Bitmap qrCodeImage = qrCode.GetGraphic(20);

            // this option will print a logo in the middle of the bar code
            //Bitmap qrCodeImage = qrCode.GetGraphic(20, Color.Black, Color.White, (Bitmap)Bitmap.FromFile("E:\\logo.png"));

            MemoryStream memoryStream = new MemoryStream();
            qrCodeImage.Save(memoryStream, ImageFormat.Png);

            // converting to base64
            memoryStream.Position = 0;
            byte[] byteBuffer = memoryStream.ToArray();

            memoryStream.Close();

            string base64String = Convert.ToBase64String(byteBuffer);
            byteBuffer = null;

            // display the barcode in image
            //Response.Write("<img width='200px' src='data:image/png;base64, " + base64String + "' />");

            return $"data:image/png;base64, {base64String}";
        }
    }
}
