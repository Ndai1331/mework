using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.MissionTasks;
using Contract.MissonTasks;
using Contract.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/mission-task/")]
    [Authorize]
    public class MissionTaskController : IMissionTaskService
    {
        private MissionTaskService _taskService;
        public MissionTaskController(MissionTaskService projectService)
        {
            _taskService = projectService;
        }
        

        [HttpPost]
        [Route("get-list-with-nav-properties")]
        public async Task<List<MissionTaskWithNavPropertiesDto>> GetListWithNavPropertiesAsync(TaskFilter input)
        {
           return  await _taskService.GetListWithNavPropertiesAsync(input);
        }

        [HttpGet]
        [Route("get-with-nav-properties/{id}")]
        public async Task<MissionTaskWithNavPropertiesDto> GetWithNavPropertiesAsync(Guid id)
        {
            return await _taskService.GetWithNavPropertiesAsync(id);
        }

        [HttpPost]
        [Route("look-up-projects")]
        public async Task<List<BasicInfoProjectDto>> LookUpProjects(TaskProjectFilter filter)
        {
           return  await _taskService.LookUpProjects(filter);
        }

        [HttpPost]
        public async  Task<MissionTaskDto> CreateAsync(CreateMissionTaskDto input)
        {
            return  await _taskService.CreateAsync(input);
        }

        [HttpPost]
        [Route("create-with-nav-properties")]

        public async Task<MissionTaskDto> CreateWithNavigationPropertiesAsync(CreateMissionTaskDto input)
        {
            return  await _taskService.CreateWithNavigationPropertiesAsync(input);
        }

        [HttpPut]
        public  async Task<MissionTaskDto> UpdateAsync(UpdateMissionTaskDto input, Guid id)
        {
            return await _taskService.UpdateAsync(input, id);
        }

        [HttpPut]
        [Route("update-with-assigned-user/{id}")]
        public async Task<MissionTaskDto> UpdateWithNavigationPropertiesAsync(UpdateMissionTaskDto input, Guid id)
        {
            return await _taskService.UpdateWithNavigationPropertiesAsync(input, id);
        }

        [HttpPut]
        [Route("update-request-for-assigned-user")]
        public async Task<MissionTaskDto> UpdateRequestForAssignedUser(TaskUpdateRequestDto input)
        {
            return await _taskService.UpdateRequestForAssignedUser(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
             await _taskService.DeleteAsync(id);
        }

        
        [HttpGet]
        [Route("{id}")]
        public async Task<MissionTaskDto> GetAsync(Guid id)
        {
           return await _taskService.GetAsync(id);
        }
    }
}