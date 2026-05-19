using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Projects;
using Contract.Identity.UserManager;
using Contract.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/project/")]
    [Authorize]
    public class ProjectController : IProjectService
    {
        private ProjectService _projectService;
        public ProjectController(ProjectService projectService)
        {
            _projectService = projectService;
        }
        [HttpPost]
        [Route("get-list-with-nav-properties")]
        public async Task<List<ProjectWithStatisticsDto>> GetListWithNavPropertiesAsync(ProjectFilter filter)
        {
           return  await _projectService.GetListWithNavPropertiesAsync(filter);
        }

        [HttpGet]
        [Route("get-participants/{id}")]
        public async Task<List<UserIdentityDto>> GetParticipants(Guid id)
        {
            var result =  await _projectService.GetParticipants(id);
            return result;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ProjectWithStatisticsDto> GetAsync(Guid id)
        {
            var result = await _projectService.GetListWithNavPropertiesAsync(new ProjectFilter()
            {
                Id = id
            });
            return result?.FirstOrDefault();
        }

        [HttpPost]
        [Route("clone/{id}")]
        public async Task<ProjectDto> CloneAsync(CreateUpdateProjectDto input, Guid id)
        {
            return await _projectService.CloneAsync(input,id);
        }

        [HttpPost]
        public async Task<ProjectDto> CreateAsync(CreateUpdateProjectDto input)
        {
            return  await _projectService.CreateAsync(input);
        }

        [HttpPost]
        [Route("create-with-assigned-user")]
        public async  Task<ProjectDto> CreateWithAssignedUserAsync(CreateUpdateProjectDto input)
        {
            return  await _projectService.CreateWithAssignedUserAsync(input);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<ProjectDto> UpdateAsync(CreateUpdateProjectDto input, Guid id)
        {
            return  await _projectService.UpdateAsync(input,id);
        }

        [HttpPut]
        [Route("update-with-assigned-user/{id}")]
        public async Task<ProjectDto> UpdateWithAssignedUserAsync(CreateUpdateProjectDto input, Guid id)
        {
            return  await _projectService.UpdateWithAssignedUserAsync(input,id);
        }

        [HttpPost]
        [Route("is-participant")]
        public async Task<bool> CheckParticipant(ParticipantCheckingRequestDto request)
        {
            return await _projectService.CheckParticipant(request);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _projectService.DeleteAsync(id);
        }
        
    }
}