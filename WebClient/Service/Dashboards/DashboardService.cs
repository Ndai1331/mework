using Contract;
using Contract.Dashboards;
using Contract.DoctorInfos;
using WebClient.RequestHttp;

namespace WebClient.Service.Dashboards
{
    public class DashboardService : IDashboardService
    {
        public DashboardService()
        {
            
        }
        public async Task<ReportDashBoardDto> GetDataDashBoard(BaseFilterByDateTimeDto filter)
        {
            return await RequestClient.PostAPIAsync<ReportDashBoardDto>($"dashboards/static-dashboard", filter);
        }
    }
}