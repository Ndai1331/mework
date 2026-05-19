using Contract.DoctorInfos;

namespace Contract.Dashboards
{
    public interface IDashboardService
    {
        Task<ReportDashBoardDto> GetDataDashBoard(BaseFilterByDateTimeDto filter);
    }
}