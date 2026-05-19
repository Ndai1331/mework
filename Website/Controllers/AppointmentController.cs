using Contract;
using Contract.Appointments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using Website.Models;
using Website.Services.Auth;

namespace Website.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ILogger<AppointmentController> _logger;
        private readonly IAuthService _authService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IOptions<RemoteAPIConfig> _remoteOptions;
        private readonly IOptions<AppConfigs> _appConfigs;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AppointmentController(
            ILogger<AppointmentController> logger,
            IAuthService authService,
            IHttpClientFactory httpClientFactory,
            IOptions<RemoteAPIConfig> remoteOptions,
            IOptions<AppConfigs> appConfigs,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _remoteOptions = remoteOptions ?? throw new ArgumentNullException(nameof(remoteOptions));
            _appConfigs = appConfigs;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto input)
        {
            try
            {
                input.TransactionId = $"{_appConfigs.Value.TransactionPrefix}{DateTimeOffset.Now.ToUnixTimeMilliseconds()}";
                //get cookie name pm_click , value : {"campaign": "string", "click": "string"}
                var pm_click = _httpContextAccessor.HttpContext.Request.Cookies["pm_click"];
                if (pm_click != null)
                {
                    var pm_click_obj = JsonConvert.DeserializeObject<dynamic>(pm_click);
                    input.Campaign = pm_click_obj?.campaign;
                    input.Click = pm_click_obj?.click;
                }

                if (input.AppointmentDate.Kind == DateTimeKind.Utc)
                    input.AppointmentDate = input.AppointmentDate.ToLocalTime();

                var auth = await _authService.AuthAsync(new Contract.Identity.UserManager.UserModel());

                var client = _httpClientFactory.CreateClient("Website");

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.Value.AppointmentUrl);
                request.Content = new StringContent(JsonConvert.SerializeObject(input), Encoding.UTF8, "application/json");

                if (auth != null && auth.ContainsKey("AccessToken"))
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + auth["AccessToken"]);

                var result = await client.SendAsync(request);
                var response = await result.Content.ReadAsStringAsync();

                var dataResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<ApiResponseBase<AppointmentDto>>(response) : null;

                if (dataResult != null)
                {
                    if (input.PaymentMethods == Core.Enum.EPaymentMethod.VNPay)
                        return RedirectToAction("PaymentProcessing", "VnPay", new { appointmentId = dataResult.Data.Id.ToString() });

                    return Json(new { url = $"/service/payment-status?id={dataResult.Data.Id}" });
                }

                return Ok(dataResult);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}