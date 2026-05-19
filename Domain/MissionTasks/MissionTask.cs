using System;
using System.Collections.Generic;
using Core.Enum;
using Domain.Comments;
using Domain.Identity.Users;
using Domain.Projects;
using Domain.TaskFiles;
using Domain.UserTasks;

namespace Domain.MissionTasks
{
    public class MissionTask
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
        public TaskStatusType TaskStatusType { get; set; } = TaskStatusType.Pending;
        public PriorityType Priority { get; set; } = PriorityType.Normal;

        public Guid CreatedBy { get; set; }
        public Guid? ProjectId { get; set; }
        public bool IsDeleted { get; set; }

        public List<UserTask> UserTasks { get; set; } = new List<UserTask>();
        public Project Project { get; set; }
        public User User { get; set; }
        public List<TaskFile> TaskFiles { get; set; }
    }
}
