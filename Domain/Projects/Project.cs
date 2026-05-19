using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Enum;
using Domain.Departments;
using Domain.Identity.Users;
using Domain.MissionTasks;
using Domain.ProjectMembers;

namespace Domain.Projects
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public  DateTime  CreationDate { get; set; }  = DateTime.Now;
        public DateTime StartDate { get; set;} = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
        public Guid CreatedBy { get; set; }
        public PriorityType Priority { get; set; } = PriorityType.Normal;
        public ProjectStatusType ProjectStatusType { get; set; } = ProjectStatusType.Pending;
        public string?   Note { get; set; }
        
        public bool IsDeleted { get; set; }
        //Navigation
        public Guid? DepartmentId { get; set; }
        public Department Department { get; set; }
        public User User { get; set; }
        public List<ProjectMember> ProjectMembers { get; set; }
        public List<MissionTask> MissionTasks { get; set; }
    }
}