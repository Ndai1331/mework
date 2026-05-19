using Contract.Wards;
using Domain.Wards;

namespace Contract.Wards
{
    public interface IWardService
    {
        Task<WardDto> CreateAsync(CreateUpdateWardDto input);
        Task<WardDto> UpdateAsync(CreateUpdateWardDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<WardDto>> GetListAsync();
        Task<WardDto> GetByIdAsync(Guid id);
   
    }
}