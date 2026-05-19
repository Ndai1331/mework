using System;
using Contract.Base;
using Core.Enum;

namespace Contract.Projects
{
    public class ProjectFilter : FilterBase
    {
        public Guid? DepartmentId { get; set; }
        public PriorityType? Priority { get; set; } = null;
        public ProjectStatusType? StatusType { get; set; } =  null;
        public Guid? UserId { get; set; } = null;
        public Guid? Id { get; set; } = null;
    }
}