using System.ComponentModel.DataAnnotations;
using Contract.ProjectTemplates;
using Core.Enum;

namespace Contract.ProjectTemplates
{
    public class ProjectTemplateRequest
    {
        public Guid? Id { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;

        public int TotalDay { get; set; } = 0;
        public bool IsDeleted { get; set; } = false;
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public PriorityType Priority { get; set; } = PriorityType.Normal;
        public ProjectStatusType ProjectStatusType { get; set; } = ProjectStatusType.Pending;
        public string ProjectTemplateMemberIds { get; set; } = string.Empty;
        public Guid? CreatedByUserId { get; set; } = Guid.Empty;
        public List<Guid>? ProjectTemplateMemberGuids { set; get; }
    }
}
