namespace Contract.Specialties
{
    public interface ISpecialtyService
    {
        Task<SpecialtyDto> CreateAsync(CreateUpdateSpecialtyDto input);
        Task<SpecialtyDto> UpdateAsync(CreateUpdateSpecialtyDto input, Guid id);
        Task DeleteAsync(Guid id);
        Task<List<SpecialtyDto>> GetListAsync();
    }
}
