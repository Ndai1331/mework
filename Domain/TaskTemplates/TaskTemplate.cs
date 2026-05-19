using Core.Enum;
using Domain.ProjectTemplates;
using Domain.StaticFiles;

namespace Domain.TaskTemplates
{
    public class TaskTemplate
    {
        public Guid Id { get; set; }
        public Guid? FileId { get; set; }
        public Guid ProjectTemplateId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public int TotalDay { get; set; }
        public string TaskTemplateMemberIds { get; set; } = string.Empty;
        public TaskStatusType TaskStatusType { get; set; } = TaskStatusType.Pending;
        public PriorityType Priority { get; set; } = PriorityType.Normal;
        public ProjectTemplate? ProjectTemplate { set; get; }
        public StaticFile? StaticFile { get; set; }
    }
}
