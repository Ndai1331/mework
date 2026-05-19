using System;
using Core.Enum;

namespace Contract.MissonTasks
{
    public class BasicTaskInfoDto
    {
        public  Guid  Id { get; set; }
        public TaskStatusType TaskStatusType { get; set; } 
        public PriorityType Priority { get; set; }
        public DateTime EndDate { get; set; }
    }
}