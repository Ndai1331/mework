using Contract.Provinces;
using Domain.Provinces;

namespace Contract.ProvinceServices
{
    public interface IProvinceService
    {
        Task<ProvinceDto> CreateAsync(CreateUpdateProvinceDto input);
        Task<ProvinceDto> UpdateAsync(CreateUpdateProvinceDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<ProvinceDto>> GetListAsync();
        Task<ProvinceDto> GetByIdAsync(Guid id);



    }
}
