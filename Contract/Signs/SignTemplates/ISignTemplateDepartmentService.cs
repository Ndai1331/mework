namespace Contract.Signs.SignTemplates
{
    public interface ISignTemplateDepartmentService
    {
        Task<List<SignTemplateDepartmentDto>> GetBySignTemplateIdAsync(int signTemplateId);
    }
}
