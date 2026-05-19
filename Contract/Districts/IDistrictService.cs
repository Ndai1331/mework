using Contract.Districts;
using Domain.Districts;

namespace Contract.Districts
{
    public interface IDistrictService
    {
        Task<DistrictDto> CreateAsync(CreateUpdateDistrictDto input);
        Task<DistrictDto> UpdateAsync(CreateUpdateDistrictDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<DistrictDto>> GetListAsync(Guid? provinceId);
        Task<DistrictDto> GetByIdAsync(Guid districtId);


    }
}