using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Core.Enum;

namespace Contract.MissonTasks
{
    public class UpdateMissionTaskDto
    {
        [Required]
        public   string Name { get; set; }
        public   string?     Description { get; set; }
        public  DateTime  StartDate { get; set; } = DateTime.Now;
        public   DateTime     EndDate { get; set; } = DateTime.Now;
        public TaskStatusType TaskStatusType { get; set; } = TaskStatusType.Pending;
        public PriorityType Priority { get; set; } = PriorityType.Normal;

        public   Guid  CreatedBy { get; set; }
        public Guid ModifyBy { get; set; }
        public  Guid?    ProjectId { get; set; }
        public List<Guid>? FileIds { get; set; } = new List<Guid>();   
        public List<Guid>? DefinedUserIds { get; set; } = new List<Guid>();
    }
}