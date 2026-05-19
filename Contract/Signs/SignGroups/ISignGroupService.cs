using Contract.Provinces;

namespace Contract.Signs.SignGroups
{
    public interface ISignGroupService
    {
        Task<SignGroupDto> CreateAsync(CreateUpdateSignGroupDto input);
        Task<SignGroupDto> UpdateAsync(CreateUpdateSignGroupDto input, int id);
        Task DeleteAsync(int id);
        Task<List<SignGroupDto>> GetAllAsync();
        Task<SignGroupDto> GetByIdAsync(int id);
    }
}
