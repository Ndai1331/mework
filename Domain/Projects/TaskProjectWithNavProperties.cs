using System.Collections.Generic;
using Domain.MissionTasks;

namespace Domain.Projects
{
    public class TaskProjectWithNavProperties
    {
        public ProjectWithNavProperties Project = new ProjectWithNavProperties();
        public List<MissionTaskWithNavProperties> MissionTasks = new List<MissionTaskWithNavProperties>();
    }
}