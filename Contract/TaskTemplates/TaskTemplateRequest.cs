using System.ComponentModel.DataAnnotations;
using Contract.TaskTemplates;
using Core.Enum;

namespace Contract.TaskTemplates
{
    public class TaskTemplateRequest
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Project Template is required")]
        public Guid ProjectTemplateId { get; set; }
        public Guid? FileId { get; set; }

        public string FileName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Task naem is required")]
        public string TaskName { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public int TotalDay { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public PriorityType Priority { get; set; } = PriorityType.Normal;
        public TaskStatusType TaskStatusType { get; set; } = TaskStatusType.Pending;
        public string TaskTemplateMemberIds { get; set; } = string.Empty;
        public Guid? CreatedByUserId { get; set; } = Guid.Empty;
        public List<Guid>? TaskTemplateMemberGuids { set; get; }
    }
}
