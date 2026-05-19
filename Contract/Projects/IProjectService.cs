using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Identity.UserManager;

namespace Contract.Projects
{
    public interface IProjectService
    {
        Task<List<ProjectWithStatisticsDto>> GetListWithNavPropertiesAsync(ProjectFilter filter);
        Task<List<UserIdentityDto>> GetParticipants(Guid id);
        Task<ProjectWithStatisticsDto> GetAsync(Guid id);
        Task<ProjectDto> CloneAsync(CreateUpdateProjectDto input, Guid id);

        Task<ProjectDto> CreateAsync(CreateUpdateProjectDto input);
        Task<ProjectDto> CreateWithAssignedUserAsync(CreateUpdateProjectDto input);
        Task<ProjectDto> UpdateAsync(CreateUpdateProjectDto input, Guid id);
        Task<ProjectDto> UpdateWithAssignedUserAsync(CreateUpdateProjectDto input, Guid id);
        Task<bool> CheckParticipant(ParticipantCheckingRequestDto request);
        Task DeleteAsync(Guid id);
    }
}