using Application.ProjectTemplates;
using Contract;
using Contract.ProjectTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/project-templates/")]
    [Authorize]
    public class ProjectTemplateController : IProjectTemplateService
    {
        private ProjectTemplateService _projectTemplateService;

        public ProjectTemplateController(ProjectTemplateService projectTemplateService)
        {
            _projectTemplateService = projectTemplateService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<Guid>> CreateAsync(ProjectTemplateRequest input)
        {
            return await _projectTemplateService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<bool>> DeleteAsync(Guid id)
        {
            return await _projectTemplateService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ApiResponseBase<ProjectTemplateDto>> GetById(Guid id)
        {
            return await _projectTemplateService.GetById(id);
        }

        [HttpPost]
        [Route("list")]
        public async Task<ApiResponseBase<List<ProjectTemplateDto>>> GetListAsync(
            ProjectTemplatePagingDto req
        )
        {
            return await _projectTemplateService.GetListAsync(req);
        }

        [HttpPost]
        [Route("update")]
        public async Task<ApiResponseBase<bool>> UpdateAsync(ProjectTemplateRequest input)
        {
            return await _projectTemplateService.UpdateAsync(input);
        }
    }
}
