using Amazon.Runtime;
using iTextSharp.text;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SignClass
{
    public class SignTextV2
    {
        private string _apiKey { get; set; }
        private string _secret { get; set; }
        private string _uri { get; set; }
        private readonly SigningAlgorithm _algorithmName = SigningAlgorithm.HmacSHA256;

        public SignTextV2(string apiKey, string secret, string uri)
        {
            //Thông tin tài khoản
            _apiKey = !string.IsNullOrWhiteSpace(apiKey) ? apiKey : "PIDTEST00001";
            _secret = !string.IsNullOrWhiteSpace(secret) ? secret : "PQiCe7fh7ttr+Igjt18YYQ4iwX7SuwP8G3KEXY4uEso=";
            _uri = !string.IsNullOrWhiteSpace(uri) ? uri : "http://hsm.3asoft.vn";
            FontFactory.RegisterDirectory("font");
        }

        public async Task<byte[]?> Signature(PdfSignRequest body)
        {
            var path = "/api/v2/pdf/sign/originaldata";
            var baseUrl = _uri.TrimEnd('/');
            var url = baseUrl + path;

            // Serialize body 1 lần để ký và gửi y hệt
            var bodyJson = JsonSerializer.Serialize(
                body,
                new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                });

            // Dùng cùng 1 "now" cho cả Date và timestamp để tránh lệch giây.
            var now = DateTimeOffset.UtcNow;
            var dateHeader = now.ToString("r");                  // RFC1123
            var timestamp = now.ToUnixTimeSeconds().ToString();
            var nonce = Guid.NewGuid().ToString("N");

            var uriObj = new Uri(url);
            var method = "POST";
            var scheme = uriObj.Scheme;                      // http / https
            var defaultPort = (scheme == "https" ? 443 : 80);
            var hostPortUrl = $"{uriObj.Host}:{(uriObj.IsDefaultPort ? defaultPort : uriObj.Port)}";
            var hostPortStd = $"{uriObj.Host}:{defaultPort}";     // ép chuẩn (80/443)
            var link = uriObj.AbsolutePath;

            // Hai biến thể Content-Type
            var contentTypeWithCharset = "application/json; charset=utf-8";
            var contentTypePlain = "application/json";

            // Hai biến thể newline
            var NLs = new[] { "\n", "\r\n" };

            // Thử các tổ hợp
            var contentTypes = new[] { contentTypeWithCharset, contentTypePlain };
            var hostPorts = new[] { hostPortUrl, hostPortStd };

            foreach (var ct in contentTypes)
            {
                // Tạo HttpContent khớp tuyệt đối với ct đang thử
                using var content = new StringContent(bodyJson, Encoding.UTF8, "application/json");
                content.Headers.ContentType = MediaTypeHeaderValue.Parse(ct);

                foreach (var NL in NLs)
                {
                    foreach (var hp in hostPorts)
                    {
                        // Ghép SignatureRaw theo đặc tả (có dòng trống cuối)
                        var signatureRaw =
                              method + NL
                            + scheme + NL
                            + hp + NL
                            + link + NL
                            + ct + NL
                            + _apiKey + NL
                            + nonce + NL
                            + dateHeader + NL
                            + bodyJson + NL;

                        byte[] signature_raw = Encoding.UTF8.GetBytes(signatureRaw.ToString());
                        var secretKeyByteArray = Convert.FromBase64String(_secret);

                        KeyedHashAlgorithm algorithm = new HMACSHA256();
                        algorithm.Key = secretKeyByteArray;
                        byte[] signatureBytes = algorithm.ComputeHash(signature_raw);
                        string digest = Convert.ToBase64String(signatureBytes);

                        var authorizationValue = $"{_algorithmName} {_apiKey}:{nonce}:{digest}:{timestamp}";

                        using var http = new HttpClient();
                        http.DefaultRequestHeaders.Clear();
                        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json") { CharSet = Encoding.UTF8.ToString() });
                        http.DefaultRequestHeaders.Add("Date", dateHeader);
                        http.DefaultRequestHeaders.Add("Authorization", authorizationValue);

                        // Gọi API
                        using var resp = await http.PostAsync(url, content);
                        var respText = await resp.Content.ReadAsStringAsync();

                        if (resp.IsSuccessStatusCode)
                        {
                            var signResp = JsonSerializer.Deserialize<PdfSignResponse>(respText)
                                           ?? new PdfSignResponse { status = -1, error = "Cannot parse response" };

                            if (signResp.status == 0 && !string.IsNullOrWhiteSpace(signResp.obj))
                            {
                                return Convert.FromBase64String(signResp.obj);
                            }

                            Console.WriteLine($"Server 200 nhưng status={signResp.status}, error={signResp.error}");
                            return null;
                        }

                        // Log ngắn gọn để so chữ ký (ẩn bớt digest)
                        if ((int)resp.StatusCode == 401)
                        {
                            Console.WriteLine("Date: " + dateHeader);
                            Console.WriteLine("Authorization: " + authorizationValue[..Math.Min(80, authorizationValue.Length)] + "...");
                            Console.WriteLine("SignatureRaw >>>\n" + signatureRaw.Replace("\r", "\\r").Replace("\n", "\\n\n") + "\n<<<");
                            Console.WriteLine("Body (len): " + bodyJson.Length);
                            Console.WriteLine("Response: " + respText);
                        }
                    }
                }
            }

            return null;
        }

    }
}
