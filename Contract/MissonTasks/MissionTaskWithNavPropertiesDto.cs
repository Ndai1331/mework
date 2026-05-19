using System.Collections.Generic;
using Contract.Files;
using Contract.Identity.UserManager;
using Domain.StaticFiles;

namespace Contract.MissonTasks
{
    public class MissionTaskWithNavPropertiesDto
    {
        public string ProjectName { get; set; }
        public MissionTaskDto MissionTask { get; set; }
        public List<UserIdentityDto> AssignedUsers { get; set; } 
        public string CreatedNameBy { get; set; }
        public List<StaticFileDto> Files { get; set; } = new List<StaticFileDto>();

    }
}