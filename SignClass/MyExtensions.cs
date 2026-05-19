using Bnnsoft.Sdk;
using SkiaSharp;
namespace SignClass
{
    public static class MyExtensions
    {
        static bool isWhitePixel(byte value)
        {
            return (255 - value) < 5;
        }
        public static void ClearToTransparent(this SKBitmap bitmap)
        {
            int pixelCount = bitmap.Width * bitmap.Height;
            SKColor[] colors = new SKColor[pixelCount];
            SKColor transparent = new SKColor(0, 0, 0, 0);

            for (int n = 0; n < pixelCount; n++)
            {
                var p = bitmap.Pixels[n];
                if (isWhitePixel(p.Alpha) && isWhitePixel(p.Red) && isWhitePixel(p.Green))
                {
                    colors[n] = transparent;
                }
                else if(isWhitePixel(p.Alpha) && isWhitePixel(p.Green) && isWhitePixel(p.Blue))
                {
                    colors[n] = transparent;
                }
                else if (isWhitePixel(p.Alpha) && isWhitePixel(p.Red) && isWhitePixel(p.Blue))
                {
                    colors[n] = transparent;
                }
                else if (isWhitePixel(p.Red) && isWhitePixel(p.Green) && isWhitePixel(p.Blue))
                {
                    colors[n] = transparent;
                }
                else 
                {
                    colors[n] = bitmap.Pixels[n];
                }
            }
            bitmap.Pixels = colors;
        }
        public static Org.BouncyCastle.X509.X509Certificate[] toX509(this ChainJson chain)
        {
            
            if (!string.IsNullOrEmpty(chain.sub))
            {
                Org.BouncyCastle.X509.X509Certificate[] rs = new Org.BouncyCastle.X509.X509Certificate[3];
                rs[0] = new Org.BouncyCastle.X509.X509CertificateParser().ReadCertificate(Convert.FromBase64String(chain.end));
                rs[1] = new Org.BouncyCastle.X509.X509CertificateParser().ReadCertificate(Convert.FromBase64String(chain.sub));
                rs[2] = new Org.BouncyCastle.X509.X509CertificateParser().ReadCertificate(Convert.FromBase64String(chain.root));
                return rs;
            }
            else
            {
                Org.BouncyCastle.X509.X509Certificate[] rs = new Org.BouncyCastle.X509.X509Certificate[2];
                rs[0] = new Org.BouncyCastle.X509.X509CertificateParser().ReadCertificate(Convert.FromBase64String(chain.end));
                rs[1] = new Org.BouncyCastle.X509.X509CertificateParser().ReadCertificate(Convert.FromBase64String(chain.root));
                return rs;
            }
        }
    }
}
