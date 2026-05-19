using Contract;
using Contract.ProjectTemplates;
using WebClient.RequestHttp;

namespace WebClient.Service.ProjectTemplates
{
    public class ProjectTemplateService : IProjectTemplateService
    {
        public async Task<ApiResponseBase<List<ProjectTemplateDto>>> GetListAsync(
            ProjectTemplatePagingDto req
        )
        {
            var datas = await RequestClient.PostAPIAsync<ApiResponseBase<List<ProjectTemplateDto>>>(
                "project-templates/list",
                req
            );

            return datas;
        }

        public async Task<ApiResponseBase<Guid>> CreateAsync(ProjectTemplateRequest input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<Guid>>(
                "project-templates/create",
                input
            );
        }

        public async Task<ApiResponseBase<ProjectTemplateDto>> GetById(Guid id)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<ProjectTemplateDto>>(
                $"project-templates/{id}"
            );
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(ProjectTemplateRequest input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<bool>>(
                "project-templates/update",
                input
            );
        }

        public async Task<ApiResponseBase<bool>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<bool>>(
                $"project-templates/{id}"
            );
        }
    }
}
