using Core.Enum;
using Domain.Identity.Users;
using Domain.TaskTemplates;

namespace Domain.ProjectTemplates
{
    public class ProjectTemplate
    {
        public Guid Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Note { get; set; }
        public int TotalDay { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public PriorityType Priority { get; set; } = PriorityType.Normal;
        public ProjectStatusType ProjectStatusType { get; set; } = ProjectStatusType.Pending;
        public string ProjectTemplateMemberIds { get; set; } = string.Empty;
        public List<TaskTemplate>? TaskTemplates { get; set; }
        public Guid? CreatedByUserId { get; set; } = Guid.Empty;
        public User? CreatedByUser { get; set; }
    }
}
