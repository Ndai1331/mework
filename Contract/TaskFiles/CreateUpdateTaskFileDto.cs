using System;

namespace Contract.TaskFiles
{
    public class CreateUpdateTaskFileDto
    {
        public Guid TaskId { get; set; }
        public Guid FileId { get; set; }
    }
}