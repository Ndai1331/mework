using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using OfficeOpenXml;
using WebClient.Exceptions;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace WebClient.Helper
{
    public static class FileHelper
    {

        public static async Task<byte[]> GetBytesOfExcelFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new NotFoundException("Not Found File");
            }
            
            FileInfo existingFile = new FileInfo(path);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage(existingFile))
            {
                return await package.GetAsByteArrayAsync();
            }
            
        }

        public static string ShortenFileName(string fileName)
        {
            if (fileName.Length > 30)
                return fileName.Substring(0, 10) + "..." + fileName.Substring(fileName.Length - 10);
            return fileName;
        }



        public static string GenerateQRCode(string link)
        {
            if (!string.IsNullOrEmpty(link))
            {
                using (var qrGenerator = new QRCodeGenerator())
                {
                    var qrCodeData = qrGenerator.CreateQrCode(link, QRCodeGenerator.ECCLevel.Q);
                    var qrCode = new Base64QRCode(qrCodeData);
                    return "data:image/png;base64," + qrCode.GetGraphic(20);
                }
            }
            return string.Empty;
        }

    }
}