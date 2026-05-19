namespace Contract.DoctorInfos
{
    public interface IDoctorInfoService
    {
        Task<DoctorInfoDto> UpdateAsync(CreateUpdateDoctorInfoWithNavigationDto input, Guid id);
        Task<DoctorInfoDto> CreateAsync(CreateUpdateDoctorInfoWithNavigationDto input);
        Task<List<DoctorInfoDto>> GetListAsync(DoctorInfoFilterPagingDto? paging = null);
        Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigationProperties(DoctorInfoFilterPagingDto? paging = null);
        Task<List<DoctorInfoWithNavigationDto>> GetListWithNavigation2Properties(DoctorInfoFilterPagingDto? paging = null);
    }
}
