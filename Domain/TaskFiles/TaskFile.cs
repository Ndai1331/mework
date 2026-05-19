using System;
using Domain.MissionTasks;
using Domain.StaticFiles;

namespace Domain.TaskFiles
{
    public class TaskFile
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; }
        public Guid FileId { get; set; }
        
        
        
        public MissionTask MissionTask { get; set; }
        public StaticFile StaticFile { get; set; }
    }
}