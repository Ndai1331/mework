using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Identity.RoleManager;
using Contract.Identity.UserManager;
using Contract.Projects;
using WebClient.RequestHttp;

namespace WebClient.Service.Projects
{
    public class ProjectService : IProjectService
    {
        public async Task<List<ProjectWithStatisticsDto>> GetListWithNavPropertiesAsync(ProjectFilter filter)
        {
            return await RequestClient.PostAPIAsync<List<ProjectWithStatisticsDto>>("project/get-list-with-nav-properties", filter);
        }

        public async Task<List<UserIdentityDto>> GetParticipants(Guid projectId)
        {
            return await RequestClient.GetAPIAsync<List<UserIdentityDto>>($"project/get-participants/{projectId}");
        }

        public async Task<ProjectWithStatisticsDto> GetAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<ProjectWithStatisticsDto>($"project/{id}");
        }

        public async Task<ProjectDto> CloneAsync(CreateUpdateProjectDto input, Guid id)
        {
            return await RequestClient.PostAPIAsync<ProjectDto>($"project/clone/{id}", input);
        }



        public async Task<ProjectDto> CreateAsync(CreateUpdateProjectDto input)
        {
            return await RequestClient.PostAPIAsync<ProjectDto>("project", input);
        }

        public async Task<ProjectDto> CreateWithAssignedUserAsync(CreateUpdateProjectDto input)
        {
            return await RequestClient.PostAPIAsync<ProjectDto>("project/create-with-assigned-user", input);

        }

        public async Task<ProjectDto> UpdateAsync(CreateUpdateProjectDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ProjectDto>($"project/{id}", input);

        }

        public async Task<ProjectDto> UpdateWithAssignedUserAsync(CreateUpdateProjectDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ProjectDto>($"project/update-with-assigned-user/{id}", input);
        }

        public async Task<bool> CheckParticipant(ParticipantCheckingRequestDto request)
        {
            return await RequestClient.PostAPIAsync<bool>($"project/is-participant", request);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"project/{id}");
        }
    }
}