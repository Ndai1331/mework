using Contract.Wards;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using Website.Models;

namespace Website.Controllers
{
    public class WardController : Controller
    {
        private readonly ILogger<WardController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IOptions<RemoteAPIConfig> _remoteOptions;

        public WardController(ILogger<WardController> logger, IHttpClientFactory httpClientFactory, IOptions<RemoteAPIConfig> remoteOptions)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _remoteOptions = remoteOptions ?? throw new ArgumentNullException(nameof(remoteOptions));
        }

        [HttpPost]
        public async Task<IActionResult> GetWardByFilter([FromBody] WardFilterPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.Value.GetWardByDistrictId);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var wards = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<WardDto>>(response) : null;

            return Ok(wards);
        }
    }
}