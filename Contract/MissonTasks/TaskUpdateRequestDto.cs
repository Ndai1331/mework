using System;
using Core.Enum;

namespace Contract.MissonTasks
{
    public class TaskUpdateRequestDto
    {
        public Guid Id { get; set; }
        public   string?     Description { get; set; }
        public TaskStatusType TaskStatusType { get; set; } = TaskStatusType.Pending;

    }
}