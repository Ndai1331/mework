using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.MissonTasks;
using Contract.Projects;
using WebClient.RequestHttp;

namespace WebClient.Service.MissionTasks
{
    public class MissionTaskService : IMissionTaskService
    {
        
        public async Task<List<MissionTaskWithNavPropertiesDto>> GetListWithNavPropertiesAsync(TaskFilter input)
        {
            return await RequestClient.PostAPIAsync<List<MissionTaskWithNavPropertiesDto>>("mission-task/get-list-with-nav-properties",input);
        }

        public async Task<MissionTaskWithNavPropertiesDto> GetWithNavPropertiesAsync(Guid id)
        {
            return await RequestClient
                .GetAPIAsync<MissionTaskWithNavPropertiesDto>($"mission-task/get-with-nav-properties/{id}");
        }

        public async Task<List<BasicInfoProjectDto>> LookUpProjects(TaskProjectFilter filter)
        {
            return await RequestClient
                .PostAPIAsync<List<BasicInfoProjectDto>>($"mission-task/look-up-projects",filter);
        }

        public async Task<MissionTaskDto> CreateAsync(CreateMissionTaskDto input)
        {
            return await RequestClient.PostAPIAsync<MissionTaskDto>("mission-task",input);
        }

        public async Task<MissionTaskDto> CreateWithNavigationPropertiesAsync(CreateMissionTaskDto input)
        {
            return await RequestClient.PostAPIAsync<MissionTaskDto>("mission-task/create-with-nav-properties",input);

        }

        public async Task<MissionTaskDto> UpdateAsync(UpdateMissionTaskDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<MissionTaskDto>($"mission-task/{id}",input);

        }

        public async Task<MissionTaskDto> UpdateWithNavigationPropertiesAsync(UpdateMissionTaskDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<MissionTaskDto>($"mission-task/update-with-assigned-user/{id}",input);
        }

        public async Task<MissionTaskDto> UpdateRequestForAssignedUser(TaskUpdateRequestDto input)
        {
            return await RequestClient.PatchAPIAsync<MissionTaskDto>($"mission-task/update-with-assigned-user",input);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"mission-task/{id}");
        }

        public async Task<MissionTaskDto> GetAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<MissionTaskDto>($"mission-task/{id}");
        }
    }
}