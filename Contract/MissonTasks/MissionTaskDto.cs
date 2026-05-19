using System;
using Core.Enum;

namespace Contract.MissonTasks
{
    public class MissionTaskDto
    {
        public  Guid  Id { get; set; }
        public   string Name { get; set; }
        public   string?     Description { get; set; }
        public  DateTime  StartDate { get; set; } = DateTime.Now;
        public   DateTime     EndDate { get; set; } = DateTime.Now;
        public TaskStatusType TaskStatusType { get; set; } 
        public PriorityType Priority { get; set; } 

        public   Guid  CreatedBy { get; set; }
        public  Guid?    ProjectId { get; set; }

    }
}