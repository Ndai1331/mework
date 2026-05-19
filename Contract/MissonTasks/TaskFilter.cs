using System;
using Contract.Base;
using Core.Enum;

namespace Contract.MissonTasks
{
    public class TaskFilter : FilterBase
    {
        
        public PriorityType? Priority { get; set; } = null;
        public TaskStatusType? StatusType { get; set; } =  null;
        public Guid? ProjectId { get; set; }
        public Guid? UserId { get; set; }
    }
}