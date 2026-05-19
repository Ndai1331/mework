using Contract.Base;
using Core.Enum;

namespace Contract.ProjectTemplates
{
    public class ProjectTemplatePagingDto : BaseFilterPagingDto
    {
        public string? ProjectName { get; set; }
        public string? Note { get; set; }
        public Guid? CreateById { get; set; }
        public bool? IsDeleted { get; set; }

        public PriorityType? Priority { get; set; } = null;
        public ProjectStatusType? StatusType { get; set; } = null;
        public DateTime? StartDay { get; set; }
        public DateTime? EndDay { get; set; }
    }
}
