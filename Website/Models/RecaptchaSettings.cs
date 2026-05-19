using Newtonsoft.Json;

namespace Website.Models
{
    public class RecaptchaSettings
    {
         public string SiteKey { get; set; }
        public string SecretKey { get; set; }
        public string VerifyUrl { get; set; }
    }

    public class RecaptchaResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("score")]
        public float Score { get; set; }

        [JsonProperty("error-codes")]
        public string[] ErrorCodes { get; set; }
    }
}
