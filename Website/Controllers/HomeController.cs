using Contract;
using Contract.DoctorInfos;
using Contract.PostCategories;
using Contract.Posts;
using Contract.QuickBookings;
using Contract.Services;
using Contract.ServiceTypes;
using Contract.Specialties;
using Contract.WebBanners;
using Core.Enum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;
using Website.Models;
using Website.Utils;

namespace Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly RecaptchaSettings _recaptchaSettings;
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly RemoteAPIConfig _remoteOptions;
        private readonly NewsInHomepageConfig _newsInHomepageConfigOptions;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly UrlConfig _urlConfig;
        public HomeController(ILogger<HomeController> logger,
                              IHttpClientFactory httpClientFactory,
                              IOptions<RemoteAPIConfig> remoteOptions,
                              IOptions<UrlConfig> urlConfig,
                              IOptions<NewsInHomepageConfig> newsInHomepageConfigOptions,
                              IOptions<RecaptchaSettings> recaptchaSettings,
                              IHttpContextAccessor httpContextAccessor)
        {
            if (remoteOptions is null)
            {
                throw new ArgumentNullException(nameof(remoteOptions));
            }

            if (newsInHomepageConfigOptions is null)
            {
                throw new ArgumentNullException(nameof(newsInHomepageConfigOptions));
            }

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _remoteOptions = remoteOptions.Value;
            _newsInHomepageConfigOptions = newsInHomepageConfigOptions.Value;
            _urlConfig = urlConfig.Value;
            _httpContextAccessor = httpContextAccessor;
            _recaptchaSettings = recaptchaSettings.Value;

        }
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Website");

            #region Get banner
            var response = await client.GetStringAsync(_remoteOptions.GetWebBanner);

            var bannerCacheData = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<WebBannerDto>>(response) : null;
            ViewData["Banners"] = bannerCacheData;
            #endregion

            ViewData["HealthInfomationIds"] = _newsInHomepageConfigOptions.HealthInformation;
            ViewData["NewsCategoryIds"] = _newsInHomepageConfigOptions.NewsCategory;
            ViewData["GetAdviceUrl"] = _urlConfig.GetAdviceUrl;
            return View();
        }
        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier, StatusCode = HttpContext.Response.StatusCode.ToString() });
        }

        [HttpPost]
        public async Task<JsonResult> GetPosts([FromBody] PostFitlerPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetPosts);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var postResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<PostSearchResultDto>>(response) : null;

            return Json(postResult?.Data?.Items);
        }

        [HttpPost]
        public async Task<JsonResult> GetServices([FromBody] ServiceFilterPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            if (filter == null)
                filter = new ServiceFilterPagingDto()
                {
                    Take = 10,
                    IsHighLight = true
                };
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetServiceAdvanceFilter);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var highlightServices = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<ServiceSearchResultDto>>(response) : null;

            return Json(highlightServices?.Data?.Items);
        }

        [HttpPost]
        public async Task<JsonResult> GetDoctors()
        {
            var client = _httpClientFactory.CreateClient("Website");

            var response = await client.GetStringAsync(_remoteOptions.GetTopRateDoctor);
            var doctors = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<DoctorInfoWithNavigationDto>>(response) : null;

            return Json(doctors);
        }

        [HttpPost]
        public async Task<JsonResult> GetSpecialties()
        {
            var client = _httpClientFactory.CreateClient("Website");

            var response = await client.GetStringAsync(_remoteOptions.GetSpecialties);
            var specialties = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<SpecialtyDto>>(response) : null;
            return Json(specialties);
        }

        [HttpPost]
        public async Task<JsonResult> GetServiceTypes([FromBody] ServiceTypeFilterPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            if (filter == null)
                filter = new ServiceTypeFilterPagingDto()
                {
                    Take = 8,
                    IsHighlight = true
                };
            var request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetServiceTypes);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var serviceTypes = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<ServiceTypeDto>>(response) : null;

            return Json(serviceTypes);
        }

        [HttpPost]
        public async Task<JsonResult> GetPostCatefories([FromBody] PostCategoryFitlerPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            if (filter == null)
                filter = new PostCategoryFitlerPagingDto()
                {
                    Ids = _newsInHomepageConfigOptions.NewsCategory,
                    Take = 10
                };
            var request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetPostCategories);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var postCategories = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<PostCategoryDto>>(response)?.OrderBy(x => x.ODX).ToList() : null;

            return Json(postCategories);
        }

        [HttpPost]
        public async Task<JsonResult> OnPostQuickBooking([FromBody] QuickBookingDto input)
        {
            if (string.IsNullOrEmpty(input.Token))
            {
                return Json(new { success = false, message = "Vui lòng xác thực captcha" });
            }

            var isValidToken = await VerifyRecaptchaToken(input.Token);
            if (!isValidToken)
            {
                return Json(new { success = false, message = "Xác thực captcha không thành công" });
            }

            var client = _httpClientFactory.CreateClient("Website");
            input.Status = QuickBookingStatus.Pending;
            var pm_click = _httpContextAccessor.HttpContext.Request.Cookies["pm_click"];
            if (pm_click != null)
            {
                // get ip address
                var ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress;
                var pm_click_obj = JsonConvert.DeserializeObject<dynamic>(pm_click);
                input.Campaign = pm_click_obj?.campaign  + (string.IsNullOrEmpty(ipAddress?.ToString()) ? "" : "|" + ipAddress?.ToString());
                input.Click = pm_click_obj?.click;
            }
            
            var request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.QuickBookingUrl);
            request.Content = new StringContent(JsonConvert.SerializeObject(input), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            if(result.IsSuccessStatusCode)
            {
                return Json(new { success = true });
            }else{
                var response = await result.Content.ReadAsStringAsync();
                return Json(new { success = false, message = response });
            }
        }

        private async Task<bool> VerifyRecaptchaToken(string token ="03AFcWeA6iNx7AxTqiTsB2oY7My2BRWw_vtGCaJw3yZKB3GwdKypAh2bin8c8WLKsJClVIw4nxXAdywu49w1r5GyUP3DW3H6CEeJlf5z0VFPScCwRcGN1XGvdAejowC3D3LbXrHJmbVyw1iEiWcBMJBfDMS5bRc2ZENA7v2b66SjBeDGtakhqxkfZ2yxQw12_qRrIvf3jEAXzWshkxpYx7e0j2c2EbFeVYLhdfoJjqMZKBwDoQJwPe_NaHEpvfcAzQYaIk8dQagHjn6Q9UtqBmAJe")
        {
            using (var client = new HttpClient())
            {
                var parameters = new Dictionary<string, string>
                {
                    {"secret", _recaptchaSettings.SecretKey},
                    {"response", token}
                };

                var response = await client.PostAsync(
                    _recaptchaSettings.VerifyUrl,
                    new FormUrlEncodedContent(parameters)
                );

                var result = await response.Content.ReadAsStringAsync();
                var recaptchaResult = JsonConvert.DeserializeObject<RecaptchaResponse>(result);
                return recaptchaResult.Success && recaptchaResult.Score >= 0.5;
            }
        }

    }
}