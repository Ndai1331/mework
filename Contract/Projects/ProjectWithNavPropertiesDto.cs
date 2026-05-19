using System.Collections.Generic;
using Contract.Departments;
using Contract.Identity.UserManager;
using Contract.MissonTasks;
using Contract.ProjectMembers;
using Domain.Departments;

namespace Contract.Projects
{
    public class ProjectWithStatisticsDto
    {
        public ProjectDto Project { get; set; }
        public string DepartmentName { get; set; }
        public string CreatedBy { get; set; }
        public List<UserIdentityDto> ProjectMember { get; set; } = new List<UserIdentityDto>();
        public double CompletedTaskPercent { get; set; }
    }
}