using Contract;
using Contract.TaskTemplates;
using WebClient.RequestHttp;

namespace WebClient.Service.TaskTemplates
{
    public class TaskTemplateService : ITaskTemplateService
    {
        public async Task<ApiResponseBase<List<TaskTemplateDto>>> GetListAsync(
            TaskTemplatePagingDto req
        )
        {
            var datas = await RequestClient.PostAPIAsync<ApiResponseBase<List<TaskTemplateDto>>>(
                "task-templates/list",
                req
            );

            return datas;
        }

        public async Task<ApiResponseBase<Guid>> CreateAsync(TaskTemplateRequest input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<Guid>>(
                "task-templates/create",
                input
            );
        }

        public async Task<ApiResponseBase<TaskTemplateDto>> GetById(Guid id)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<TaskTemplateDto>>(
                $"task-templates/{id}"
            );
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(TaskTemplateRequest input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<bool>>(
                "task-templates/update",
                input
            );
        }

        public async Task<ApiResponseBase<bool>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<bool>>(
                $"task-templates/{id}"
            );
        }

        public async Task<ApiResponseBase<List<TaskTemplateDto>>> GetByProjectId(Guid projectId)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<List<TaskTemplateDto>>>(
                $"task-templates/get-by-project/{projectId}"
            );
        }
    }
}
