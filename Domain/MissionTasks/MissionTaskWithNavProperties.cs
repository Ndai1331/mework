using System.Collections.Generic;
using Domain.Identity.Users;
using Domain.StaticFiles;

namespace Domain.MissionTasks
{
    public class MissionTaskWithNavProperties
    {
        
        public string ProjectName { get; set; }
        public MissionTask MissionTask { get; set; }
        public List<UserIdentity> AssignedUsers { get; set; } = new List<UserIdentity>();
        public string CreatedNameBy { get; set; }
        
        public List<StaticFile> Files { get; set; } = new List<StaticFile>();

    }
}