using System;
using Contract.ProjectMembers;
using Core.Enum;

namespace Contract.Projects
{
    public class ProjectDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public  DateTime  CreatedDate { get; set; } 
        public DateTime StartDate { get; set;} = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
        public PriorityType Priority { get; set; } 
        public ProjectStatusType ProjectStatusType { get; set; } 

        public string?   Note { get; set; }
        
        public Guid CreatedBy { get; set; }
        public Guid? DepartmentId { get; set; }


        public List<ProjectMemberDto> ProjectMembers { set; get; } = new List<ProjectMemberDto>();

    }
}