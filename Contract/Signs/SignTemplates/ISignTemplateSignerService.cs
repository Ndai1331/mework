namespace Contract.Signs.SignTemplates
{
    public interface ISignTemplateSignerService
    {
        Task<List<SignTemplateSignerDto>> GetBySignTemplateIdAsync(int signTemplateId);
    }
}
