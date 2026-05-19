using Amazon.Runtime;
using Bnn.SignLib;
using Bnnsoft.Sdk;
using iTextSharp.text;

namespace SignClass
{
    public class SignText
    {
        public string ApiKey { get; set; }
        public string Secret { get; set; }
        public string Uri { get; set; }
        VinHsmServiceClient SignClient;

        public static int TYPE_PDFSIGNATURE_DONTSHOW = 0;
        public static int TYPE_PDFSIGNATURE_TEXT = 1;
        public static int TYPE_PDFSIGNATURE_IMA = 2;
        public static int TYPE_PDFSIGNATURE_TEXTIMA = 3;
        public SignText(string apiKey, string secret, string uri)
        {
            //Thông tin tài khoản
            ApiKey = !string.IsNullOrWhiteSpace(apiKey) ? apiKey : "d57534dc1343422380efc195758376a5";
            Secret = !string.IsNullOrWhiteSpace(secret) ? secret : "99kbg/0pQklIOPOcaRGn+pl8RQaiyCdfwqA9/5ue";
            Uri = !string.IsNullOrWhiteSpace(uri) ? uri : "https://sign-hn5.vin-hsm.com";
            FontFactory.RegisterDirectory("font");
            SignClient = new VinHsmServiceClient(new BasicAWSCredentials(ApiKey, Secret), new SignserverConfig()
            {
                ServiceURL = Uri
            });
        }

        public byte[]? SignTextLocation(SignPdfInput input)
        {
            try
            {
                SignByte signByte = new SignByte(SignClient);
                byte[] bytes = input.datapdf;
                var pdf = new Bnn.SignLib.PdfHash(bytes, signByte);
                var locs = pdf.GetTextLocations(input.textsign, input.pagesign);
                if (locs.Count > 0)
                {
                    var loc = locs[0];
                    input.xpoint = (int)loc.Rectangle.Left - input.width / 2;
                    input.ypoint = (int)loc.Rectangle.Bottom - input.height;
                    input.pagesign = loc.Page;
                    CertStore certStore = CertStore.Instance;
                    var chain = certStore.getX509Chain(SignClient);
                    var cert = chain[0];
                    if (input.typesignature < 1 || input.typesignature > 3)
                        input.typesignature = 1;
                    if (string.IsNullOrWhiteSpace(input.signaturename))
                        input.signaturename = "KySoDienTu";
                    var signed = pdf.SignPdfHash(cert, chain, DateTime.Now, input.hashalg, input.typesignature, input.condau, input.chukytuoi, input.nguoiky, input.chucvu, input.signaturename,
                        input.pagesign, input.xpoint, input.ypoint, input.width, input.height, input.imgwidth, input.imgheight, input.borderstyle, input.bordercolor, input.fontcolor, input.fontname, input.fontstyle, input.fontsize, input.tylecondau, input.tylechukytuoi, input.textscale, input.padleft, input.padtop);

                    return signed;
                    //File.WriteAllBytes(Guid.NewGuid().ToString() + "loc.signed.pdf", signed);
                }

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            finally
            {

            }
            return null;
        }



        public byte[]? SignTextLocationCustomize(SignPdfInput input, int xOffset = 0, int yOffset = 0)
        {
            try
            {
                SignByte signByte = new SignByte(SignClient);
                byte[] bytes = input.datapdf;
                var pdf = new PdfHash(bytes, signByte);
                var locs = pdf.GetTextLocations(input.textsign, input.pagesign);
                if (locs.Count > 0)
                {
                    var loc = locs[0];
                    input.xpoint = (int)loc.Rectangle.Left - xOffset - input.width / 2;
                    input.ypoint = yOffset + (int)loc.Rectangle.Bottom - input.height;
                    input.pagesign = loc.Page;
                    CertStore certStore = CertStore.Instance;
                    var chain = certStore.getX509Chain(SignClient);
                    var cert = chain[0];
                    if (input.typesignature < 1 || input.typesignature > 3)
                        input.typesignature = 1;
                    if (string.IsNullOrWhiteSpace(input.signaturename))
                        input.signaturename = "KySoDienTu";
                    var signed = pdf.SignPdfHashThumbnail(cert, chain, DateTime.Now, input.hashalg, input.typesignature, input.condau, input.chukytuoi, input.nguoiky, input.chucvu, input.signaturename,
                        input.pagesign, input.xpoint, input.ypoint, input.width, input.height, input.imgwidth, input.imgheight, input.borderstyle, input.bordercolor, input.fontcolor, input.fontname, input.fontstyle, input.fontsize, input.tylecondau, input.tylechukytuoi, input.textscale, input.padleft, input.padtop,
                        new GraphicCreator());

                    return signed.Pdf;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            finally
            {

            }
            return null;
        }

        public byte[]? SignTextLocationCustomizeV2(SignPdfInput input, int xOffset = 0, int yOffset = 0)
        {
            try
            {
                SignByte signByte = new SignByte(SignClient);
                byte[] bytes = input.datapdf;
                var pdf = new PdfHash(bytes, signByte);
                var locs = pdf.GetTextLocations(input.textsign, input.pagesign);
                if (locs.Count > 0)
                {
                    var loc = locs[0];
                    // Calculate the center of the text rectangle
                    input.xpoint = (int)loc.Rectangle.Left - xOffset / 2 - input.width / 2;
                    input.ypoint = yOffset + (int)loc.Rectangle.Bottom - input.height;
                    input.pagesign = loc.Page;

                    CertStore certStore = CertStore.Instance;
                    var chain = certStore.getX509Chain(SignClient);
                    var cert = chain[0];

                    if (input.typesignature < 1 || input.typesignature > 3)
                        input.typesignature = 1;
                    if (string.IsNullOrWhiteSpace(input.signaturename))
                        input.signaturename = "KySoDienTu";

                    var signed = pdf.SignPdfHashThumbnail(cert, chain, DateTime.Now, input.hashalg, input.typesignature, input.condau, input.chukytuoi, input.nguoiky, input.chucvu, input.signaturename,
                        input.pagesign, input.xpoint, input.ypoint, input.width, input.height, input.imgwidth, input.imgheight, input.borderstyle, input.bordercolor, input.fontcolor, input.fontname, input.fontstyle, input.fontsize, input.tylecondau, input.tylechukytuoi, input.textscale, input.padleft, input.padtop,
                        new GraphicCreator());

                    return signed.Pdf;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            finally
            {
            }
            return null;
        }
    }
}

