using Application.TaskTemplates;
using Contract;
using Contract.TaskTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/task-templates/")]
    [Authorize]
    public class TaskTemplateController : ITaskTemplateService
    {
        private TaskTemplateService _taskTemplateService;

        public TaskTemplateController(TaskTemplateService taskTemplateService)
        {
            _taskTemplateService = taskTemplateService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<Guid>> CreateAsync(TaskTemplateRequest input)
        {
            return await _taskTemplateService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<bool>> DeleteAsync(Guid id)
        {
            return await _taskTemplateService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ApiResponseBase<TaskTemplateDto>> GetById(Guid id)
        {
            return await _taskTemplateService.GetById(id);
        }

        [HttpGet]
        [Route("get-by-project/{projectId}")]
        public async Task<ApiResponseBase<List<TaskTemplateDto>>> GetByProjectId(Guid projectId)
        {
            return await _taskTemplateService.GetByProjectId(projectId);
        }

        [HttpPost]
        [Route("list")]
        public async Task<ApiResponseBase<List<TaskTemplateDto>>> GetListAsync(
            TaskTemplatePagingDto req
        )
        {
            return await _taskTemplateService.GetListAsync(req);
        }

        [HttpPost]
        [Route("update")]
        public async Task<ApiResponseBase<bool>> UpdateAsync(TaskTemplateRequest input)
        {
            return await _taskTemplateService.UpdateAsync(input);
        }
    }
}
