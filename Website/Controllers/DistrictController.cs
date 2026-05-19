using Contract.Districts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Website.Models;

namespace Website.Controllers
{
    public class DistrictController : Controller
    {
        private readonly ILogger<DistrictController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IOptions<RemoteAPIConfig> _remoteOptions;

        public DistrictController(ILogger<DistrictController> logger, IHttpClientFactory httpClientFactory, IOptions<RemoteAPIConfig> remoteOptions)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _remoteOptions = remoteOptions ?? throw new ArgumentNullException(nameof(remoteOptions));
        }

        [HttpGet]
        public async Task<IActionResult> GetDistrictByProvinceId(Guid? provinceId)
        {
            if (provinceId == null)
                return Ok(default);

            var client = _httpClientFactory.CreateClient("Website");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, string.Format(_remoteOptions.Value.GetDistrictByProvinceId, provinceId));

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var districts = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<DistrictDto>>(response) : null;

            return Ok(districts);
        }
    }
}