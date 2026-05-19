using System.Collections.Generic;
using Domain.ProjectMembers;

namespace Domain.Projects
{
    public class ProjectWithNavProperties
    {
        public Project Project { get; set; }
        public List<ProjectMember> Member { get; set; }
        
    }
}