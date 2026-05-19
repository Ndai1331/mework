using Contract.BloodTypes;

namespace Contract.BloodTypeServices
{
    public interface IBloodTypeService
    {
        Task<BloodTypeDto> CreateAsync(CreateUpdateBloodTypeDto input);
        Task<BloodTypeDto> UpdateAsync(CreateUpdateBloodTypeDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<BloodTypeDto>> GetListAsync();
        

    }
}