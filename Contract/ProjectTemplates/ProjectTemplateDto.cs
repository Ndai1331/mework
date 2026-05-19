using Contract.ProjectTemplates;
using Core.Enum;

namespace Contract.ProjectTemplates
{
    public class ProjectTemplateDto
    {
        public Guid Id { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public string? CreatedByFullName { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string? Note { get; set; }
        public int TotalDay { get; set; } = 0;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public PriorityType Priority { get; set; } = PriorityType.Normal;
        public ProjectStatusType ProjectStatusType { get; set; } = ProjectStatusType.Pending;
        public string ProjectTemplateMemberIds { get; set; } = string.Empty;
        public List<Guid>? ProjectTemplateMemberGuids
        {
            get
            {
                List<Guid> result = new List<Guid>();
                if (!string.IsNullOrWhiteSpace(ProjectTemplateMemberIds))
                {
                    result = ProjectTemplateMemberIds
                        .Split(',')
                        .Where(g =>
                        {
                            Guid temp;
                            return Guid.TryParse(g, out temp);
                        })
                        .Select(g => Guid.Parse(g))
                        .ToList();
                }
                return result;
            }
        }
    }
}
