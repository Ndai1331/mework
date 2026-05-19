using System;
using System.Collections.Generic;
using Core.Enum;

namespace Contract.Projects
{
    public class CreateUpdateProjectDto
    {
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
        public Guid CreatedBy { get; set; }
        public PriorityType Priority { get; set; } = PriorityType.Normal;
        public string? Note { get; set; }
        public ProjectStatusType ProjectStatusType { get; set; } = ProjectStatusType.Pending;

        public List<Guid> MemberIds { get; set; }
        public Guid? ProjectTemplateId { get; set; }
        public Guid? DepartmentId { get; set; }
    }
}
