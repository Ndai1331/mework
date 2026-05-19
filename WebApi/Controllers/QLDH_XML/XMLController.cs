using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XMLs;
using Contract.Statistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML/")]
    [Authorize]
	public class XMLController
    {
        private readonly XMLService _xmlService;
        public XMLController(XMLService xmlService)
        {
            _xmlService = xmlService;
        }

        [HttpPost]
        [Route("dashboard")]
        public async Task<ApiResponseBase<XMLDashboardDto>> GetDashboardService(StatisticFilter filter)
		{
            return await _xmlService.GetDashboardService(filter);
        }
	}
}