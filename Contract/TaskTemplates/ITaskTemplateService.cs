namespace Contract.TaskTemplates
{
    public interface ITaskTemplateService
    {
        Task<ApiResponseBase<List<TaskTemplateDto>>> GetByProjectId(Guid projectId);
        Task<ApiResponseBase<TaskTemplateDto>> GetById(Guid id);
        Task<ApiResponseBase<List<TaskTemplateDto>>> GetListAsync(TaskTemplatePagingDto req);
        Task<ApiResponseBase<Guid>> CreateAsync(TaskTemplateRequest input);
        Task<ApiResponseBase<bool>> UpdateAsync(TaskTemplateRequest input);
        Task<ApiResponseBase<bool>> DeleteAsync(Guid id);
    }
}
