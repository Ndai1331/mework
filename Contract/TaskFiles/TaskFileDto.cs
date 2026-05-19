using System;

namespace Contract.TaskFiles
{
    public class TaskFileDto
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; }
        public Guid FileId { get; set; }
    }
}