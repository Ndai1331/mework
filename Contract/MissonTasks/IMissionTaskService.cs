using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Identity.UserManager;
using Contract.Projects;
using Domain.MissionTasks;

namespace Contract.MissonTasks
{
    public interface IMissionTaskService
    {
        Task<List<MissionTaskWithNavPropertiesDto>> GetListWithNavPropertiesAsync(TaskFilter input);
        Task<MissionTaskWithNavPropertiesDto> GetWithNavPropertiesAsync(Guid id);
        Task<List<BasicInfoProjectDto>> LookUpProjects(TaskProjectFilter filter);

        Task<MissionTaskDto> CreateAsync(CreateMissionTaskDto input);
        Task<MissionTaskDto> CreateWithNavigationPropertiesAsync(CreateMissionTaskDto input);
        Task<MissionTaskDto> UpdateAsync(UpdateMissionTaskDto input,Guid id);
        Task<MissionTaskDto> UpdateWithNavigationPropertiesAsync(UpdateMissionTaskDto input,Guid id);
        Task<MissionTaskDto> UpdateRequestForAssignedUser(TaskUpdateRequestDto input);
        Task DeleteAsync(Guid id);
        Task<MissionTaskDto> GetAsync(Guid id);


    }
}