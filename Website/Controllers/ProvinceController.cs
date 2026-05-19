using Contract.Provinces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using Website.Models;

namespace Website.Controllers
{
    public class ProvinceController : Controller
    {
        private readonly ILogger<ProvinceController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IOptions<RemoteAPIConfig> _remoteOptions;

        public ProvinceController(ILogger<ProvinceController> logger, IHttpClientFactory httpClientFactory, IOptions<RemoteAPIConfig> remoteOptions)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _remoteOptions = remoteOptions ?? throw new ArgumentNullException(nameof(remoteOptions));
        }

        [HttpPost]
        public async Task<IActionResult> GetPostsPanel([FromBody] ProvinceFilterPagingDto filter)
        {
            var client = _httpClientFactory.CreateClient("Website");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _remoteOptions.Value.GetProvince);
            request.Content = new StringContent(JsonConvert.SerializeObject(filter), Encoding.UTF8, "application/json");

            var result = await client.SendAsync(request);
            var response = await result.Content.ReadAsStringAsync();

            var postResult = !string.IsNullOrEmpty(response) ? JsonConvert.DeserializeObject<List<ProvinceDto>>(response) : null;

            return Ok(postResult);
        }
    }
}