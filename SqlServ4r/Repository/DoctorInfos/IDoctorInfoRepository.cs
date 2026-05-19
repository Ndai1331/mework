using Contract;
using Contract.DoctorInfos;
using Domain.DoctorInfos;

namespace SqlServ4r.Repository.DoctorInfos
{
    public interface IDoctorInfoRepository
    {
        Task<List<DoctorInfo>> GetListByRoles(DoctorInfoFilterPagingDto? paging = null);
        Task<List<DoctorInfoWithNavigation>> GetListWithNavigationProperties(DoctorInfoFilterPagingDto? paging = null);
        Task<List<DoctorInfoWithNavigation>> GetListWithNavigation2Properties(DoctorInfoFilterPagingDto? paging = null);
        Task<ReportDashBoardDto> GetDataDashBoard(BaseFilterByDateTimeDto filter);
    }
}
