using Application.Dashboards;
using Contract;
using Contract.DoctorInfos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/dashboards/")]
    [Authorize]
    public class DashboardController
    {
        private readonly DashboardService _dashboardService;

        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpPost]
        [Route("static-dashboard")]
        [AllowAnonymous]
        public async Task<ReportDashBoardDto> GetStaticDashBoard(BaseFilterByDateTimeDto filter)
        {
            return await _dashboardService.GetDataDashBoard(filter);
        }

    }
}
