using Contract;
using Contract.DoctorInfos;
using Contract.Services;
using Core.Enum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using Website.Models;
using Website.Services.Auth;

namespace Website.Controllers
{
	[Route("doctor/")]
	public class DoctorController : Controller
    {
        private readonly ILogger<DoctorController> _logger;
		private readonly IAuthService _authService;
		private readonly IHttpClientFactory _httpClientFactory;
        private readonly UrlConfig _urlConfig;
        private readonly RemoteAPIConfig _remoteOptions;

        public DoctorController(ILogger<DoctorController> logger, IAuthService authService, IHttpClientFactory httpClientFactory, IOptions<RemoteAPIConfig> remoteOptions, IOptions<UrlConfig> urlConfig)
        {
            _logger = logger;
			_authService = authService;
			_httpClientFactory = httpClientFactory;
            _urlConfig = urlConfig.Value;
            _remoteOptions = remoteOptions.Value;
        }
        [Route("")]
        public async Task<IActionResult> Index(string? fullName, string? departmentName)
        {
            var client = _httpClientFactory.CreateClient("Website");

            #region Get highlight service
            var request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetServiceAdvanceFilter);
            ServiceFilterPagingDto filter = new ServiceFilterPagingDto()
            {
                Take = 10,
                IsHighLight = true
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var highlightServices = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<ServiceSearchResultDto>>(response) : null;

            ViewData["HightlightServices"] = highlightServices?.Data?.Items;
            #endregion

            if (!string.IsNullOrEmpty(departmentName))
            {
                ViewData["Keyword"] = departmentName;
                ViewData["SpecialtyType"] = WebDoctorFilterEnum.Specialty;
            }
            else
            {
                ViewData["Keyword"] = fullName;
                ViewData["SpecialtyType"] = WebDoctorFilterEnum.Doctor;
            }

            return View();
        }
        
        [Route("{slug}_sf_{id}")]
        public async Task<IActionResult> DoctorDetail(string? slug, string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Redirect("nhan-vien");
            }

            var client = _httpClientFactory.CreateClient("Website");

            #region Get highlight service
            var request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetServiceAdvanceFilter);
            ServiceFilterPagingDto filter = new ServiceFilterPagingDto()
            {
                Take = 10,
                IsHighLight = true
            };

            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var highlightServices = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<ServiceSearchResultDto>>(response) : null;

            ViewData["HightlightServices"] = highlightServices?.Data?.Items;
            #endregion

            #region Get Doctor
            request = new HttpRequestMessage(HttpMethod.Get, string.Format(_remoteOptions.GetDoctorById, id));
            
            result = await client.SendAsync(request);
            response = await result.Content.ReadAsStringAsync();

            var doctorResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<DoctorInfoWithNavigationDto>(response) : null;

            ViewData["Doctor"] = doctorResult;
            #endregion

            ViewData["GetAdviceUrl"] = _urlConfig.GetAdviceUrl;
			ViewData["UserId"] = _authService.GetUserId();

			return View();
        }

        [HttpPost]
        [Route("getDoctorsPanel")]
        public async Task<IActionResult> GetDoctorsPanel([FromBody] DoctorInfoFilterPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetDoctorAdvanceFilter);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var doctorResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<DoctorSearchResultDto>(response) : null;

            ViewData["DoctorResult"] = doctorResult;
            ViewData["CurPage"] = (int)((decimal)filter.Skip / (filter.Take != 0 ? filter.Take : 1)) + 1;
            
            var totalPage = (int)Math.Ceiling((decimal)(doctorResult?.TotalItems ?? 0) / (filter.Take != 0 ? filter.Take : 1));
            ViewData["TotalPage"] = totalPage;
            ViewData["Pages"] = Enumerable.Range(1, totalPage).ToList();

            return PartialView("_DoctorResult", ViewData);
        }



        [HttpPost]
        [Route("getAllDoctor")]
        public async Task<DoctorSearchResultDto> getAllDoctor([FromBody] DoctorInfoFilterPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.GetDoctorAdvanceFilter);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var doctorResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<DoctorSearchResultDto>(response) : null;
            return doctorResult;
        }
    }
}