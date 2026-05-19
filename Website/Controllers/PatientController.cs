using System.Text;
using Contract;
using Contract.Appointments;
using Contract.Identity.UserManager;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Contract.QLDH_XML.XML_KSKs;
using Contract.QLDH_XML.XML_THUOCs;
using Domain.Identity.UserRoles;
using Domain.Identity.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Website.Models;
using Website.Models.ResponseModels;
using Website.Services.Auth;

namespace Website.Controllers
{
    [Route("patient/")]
    public class PatientController : Controller
    {
        private readonly ILogger<PatientController> _logger;
        private readonly IAuthService _authService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly RemoteAPIConfig _remoteOptions;

        public PatientController(ILogger<PatientController> logger, IAuthService authService, IHttpClientFactory httpClientFactory, IOptions<RemoteAPIConfig> remoteOptions)
        {
            if (remoteOptions is null)
            {
                throw new ArgumentNullException(nameof(remoteOptions));
            }

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _remoteOptions = remoteOptions.Value;
        }

        [Route("tra-cuu-thong-tin-kham-chua-benh")]
        public async Task<IActionResult> Index()
        {
            string token = _authService.GetUserToken();
            if(!string.IsNullOrEmpty(token)) ViewData["AccessToken"] = token;
            ViewData["DeviceId"] = _authService.GetDeviceId();
            ViewData["UserCode"] = _authService.GetUserCode();
            ViewData["DataURL"] = $"{_remoteOptions.BaseWebviewUrl}{_remoteOptions.WebviewUrl}";
            CheckinResponseModel model = new CheckinResponseModel() { Items = new List<XML_CHECKINDto>()};
            var client = _httpClientFactory.CreateClient("Website");
            XMLFilterPagingDto input = new XMLFilterPagingDto() { MA_BN = _authService.GetUserCode() +"_"+ _authService.GetDeviceId() };
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetCheckin);
            request.Content = new StringContent(JsonConvert.SerializeObject(input), Encoding.UTF8, "application/json");
            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();
            var dataResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<List<XML_CHECKINDto>>>(response) : null;
            if (dataResult.IsSuccess)
            {
                model.Items = dataResult.Data;
            }
            return View(model);
        }

        [Route("ksk/malk={malk}")]
        public async Task<IActionResult> PatientKSK(string malk)
        {
            KSKResponseModel model = new KSKResponseModel() { MaLK  = malk };

            var client = _httpClientFactory.CreateClient("Website");
            XMLFilterPagingDto input = new XMLFilterPagingDto() {
                MA_BN = string.Empty,
                MA_LK = malk
            };

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetKSK);
            request.Content = new StringContent(JsonConvert.SerializeObject(input), Encoding.UTF8, "application/json");
            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();
            var resultKSK = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<List<XML_KSKDto>>>(response) : null;
            if (resultKSK.IsSuccess)
            {
                model.KSKDto = resultKSK.Data.FirstOrDefault() != null ? resultKSK.Data.FirstOrDefault() : new XML_KSKDto();
            }
            
            request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetKQKSK);
            result = await client.SendAsync(request);
            response = await result.Content.ReadAsStringAsync();
            var resultKSKKQ = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<List<XML_KQ_KSKDto>>>(response) : null;
            if (resultKSKKQ.IsSuccess)
            {
                model.KSKKQDto = (resultKSKKQ.Data != null && resultKSKKQ.Data.FirstOrDefault() != null) ? resultKSKKQ.Data.FirstOrDefault() : new XML_KQ_KSKDto();
            }

            return View(model);
        }

        [Route("thuoc/malk={malk}")]
        public async Task<IActionResult> PatientThuoc(string malk)
        {
            ThuocResponseModel model = new ThuocResponseModel() {  };

            var client = _httpClientFactory.CreateClient("Website");
            XMLFilterPagingDto input = new XMLFilterPagingDto()
            {
                MA_BN = string.Empty,
                MA_LK = malk
            };

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetThuoc);
            request.Content = new StringContent(JsonConvert.SerializeObject(input), Encoding.UTF8, "application/json");
            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();
            var resultThuoc = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<List<XML_THUOCDto>>>(response) : null;
            if (resultThuoc.IsSuccess)
            {
                model.Thuocs = resultThuoc.Data;
            }

            request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetCheckin);
            result = await client.SendAsync(request);
            response = await result.Content.ReadAsStringAsync();
            var resultCheckin = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<List<XML_CHECKINDto>>>(response) : null;
            if (resultCheckin.IsSuccess)
            {
                model.Checkin = (resultCheckin.Data != null && resultCheckin.Data.FirstOrDefault() != null) ? resultCheckin.Data.FirstOrDefault() : new XML_CHECKINDto();
            }

            return View(model);
        }


        [Route("dvcls/malk={malk}")]
        public async Task<IActionResult> PatientDVCLS(string malk)
        {
            DVCLSResponseModel model = new DVCLSResponseModel() { };

            var client = _httpClientFactory.CreateClient("Website");
            XMLFilterPagingDto input = new XMLFilterPagingDto()
            {
                MA_BN = string.Empty,
                MA_LK = malk
            };

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetDVCLS);
            request.Content = new StringContent(JsonConvert.SerializeObject(input), Encoding.UTF8, "application/json");
            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();
            var resultDVCLS = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<List<XML_DVCLSDto>>>(response) : null;
            if (resultDVCLS.IsSuccess)
            {
                model.DVCLSs = resultDVCLS.Data;
            }

            request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetCheckin);
            result = await client.SendAsync(request);
            response = await result.Content.ReadAsStringAsync();
            var resultCheckin = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<List<XML_CHECKINDto>>>(response) : null;
            if (resultCheckin.IsSuccess)
            {
                model.Checkin = (resultCheckin.Data != null && resultCheckin.Data.FirstOrDefault() != null) ? resultCheckin.Data.FirstOrDefault() : new XML_CHECKINDto();
            }

            return View(model);
        }


        [Route("thong-tin-ca-nhan")]
        public async Task<IActionResult> PatientDetail()
        {
            ViewData["UserCode"] = _authService.GetUserCode();
            var userIdStr = _authService.GetUserId();
            if (Guid.TryParse(userIdStr, out Guid userId))
            {
                var client = _httpClientFactory.CreateClient("Website");

                var request = new HttpRequestMessage(HttpMethod.Get, string.Format(_remoteOptions.GetPatient, userId));

                var result = await client.SendAsync(request);
                var response = await result.Content.ReadAsStringAsync();

                var patientResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<UserWithNavigationPropertiesDto>>(response) : null;

                ViewData["Patient"] = patientResult?.Data;
            }

            return View();
        }

        [HttpPost]
        [Route("sign-up")]
        public async Task<IActionResult> SignUpAsync([FromBody] CreateUserDto input)
        {
            try
            {
                var result = await _authService.SignUpAsync(input);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateUserModel input)
        {
            try
            {
                var userIdStr = _authService.GetUserId();
                if (Guid.TryParse(userIdStr, out Guid userId))
                {
                    var result = await _authService.UpdateAsync(input, userId);

                    if (result == null)
                        return NotFound("Không tìm thấy thông tin!");
                    return Ok(result);
                }
                else
                    return NotFound("Paitent not found!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("upload-file")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            try
            {
                var result = await _authService.UploadImage(file);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}