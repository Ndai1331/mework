using Contract.AppConfigs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Website.Models;

namespace Website.Controllers
{
    [Route("page/")]
    public class CustomPageController : Controller
    {
        private readonly ILogger<CustomPageController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IOptions<RemoteAPIConfig> _remoteOptions;

        public CustomPageController(ILogger<CustomPageController> logger,
                                    IHttpClientFactory httpClientFactory,
                                    IOptions<RemoteAPIConfig> remoteOptions)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _remoteOptions = remoteOptions ?? throw new ArgumentNullException(nameof(remoteOptions));
        }
        [Route("terms")]
        [Route("conditions")]
        [Route("introduction")]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Website");

            var response = await client.GetStringAsync(_remoteOptions.Value.GetAppConfig);

            var appConfigData = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<AppConfigDto>(response) : null;

            if (Request.Path.Value?.ToLower().EndsWith($"/{nameof(appConfigData.Terms).ToLower()}") == true)
            {
                ViewData["HTML"] = appConfigData?.Terms;
                ViewData["Title"] = "Điều khoản dịch vụ";
            }
            else if (Request.Path.Value?.ToLower().EndsWith($"/{nameof(appConfigData.Introduction).ToLower()}") == true)
            {
                ViewData["HTML"] = appConfigData?.Introduction;
                ViewData["Title"] = "Giới thiệu";
            }
            else if (Request.Path.Value?.ToLower().EndsWith($"/{nameof(appConfigData.Conditions).ToLower()}") == true)
            {
                ViewData["HTML"] = appConfigData?.Conditions;
                ViewData["Title"] = "Chính sách bảo mật";
            }

            return View();
        }
    }
}