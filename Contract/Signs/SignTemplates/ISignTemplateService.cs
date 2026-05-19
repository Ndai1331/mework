namespace Contract.Signs.SignTemplates
{
    public interface ISignTemplateService
    {
        Task<SignTemplateDto> CreateAsync(CreateUpdateSignTemplateDto input);
        Task<SignTemplateDto> UpdateAsync(CreateUpdateSignTemplateDto input, int id);
        Task DeleteAsync(int id);
        Task<List<SignTemplateDto>> GetAllAsync(SignTemplateFilter? filter);
        Task<SignTemplateDto> GetByIdAsync(int id);
    }
}
