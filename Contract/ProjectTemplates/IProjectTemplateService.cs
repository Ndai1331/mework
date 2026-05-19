namespace Contract.ProjectTemplates
{
    public interface IProjectTemplateService
    {
        Task<ApiResponseBase<ProjectTemplateDto>> GetById(Guid id);
        Task<ApiResponseBase<List<ProjectTemplateDto>>> GetListAsync(ProjectTemplatePagingDto req);
        Task<ApiResponseBase<Guid>> CreateAsync(ProjectTemplateRequest input);
        Task<ApiResponseBase<bool>> UpdateAsync(ProjectTemplateRequest input);
        Task<ApiResponseBase<bool>> DeleteAsync(Guid id);
    }
}
