using System.Collections.Generic;
using Domain.Departments;
using Domain.Identity.Users;
using Domain.MissionTasks;
using Domain.ProjectMembers;

namespace Domain.Projects
{
    public class ProjectWithStatistics
    {
        public Project Project { get; set; }
        public string CreatedBy { get; set; }
        public string DepartmentName { get; set; }
        public List<UserIdentity> ProjectMember { get; set;}
        public double CompletedTaskPercent { get; set; }
    }
}