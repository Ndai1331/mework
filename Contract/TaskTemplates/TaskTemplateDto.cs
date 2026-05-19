using Contract.TaskTemplates;
using Core.Enum;

namespace Contract.TaskTemplates
{
    public class TaskTemplateDto
    {
        public Guid Id { get; set; }
        public Guid? FileId { get; set; }
        public Guid ProjectTemplateId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string TaskName { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public int TotalDay { get; set; }
        public TaskStatusType TaskStatusType { get; set; } = TaskStatusType.Pending;
        public PriorityType Priority { get; set; } = PriorityType.Normal;

        public string TaskTemplateMemberIds { get; set; } = string.Empty;
        public List<Guid>? TaskTemplateMemberGuids
        {
            get
            {
                List<Guid> result = new List<Guid>();
                if (!string.IsNullOrWhiteSpace(TaskTemplateMemberIds))
                {
                    result = TaskTemplateMemberIds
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


        public List<string>? TaskTemplateMemberFullName
        {
            get;set;
        }

    }
}
