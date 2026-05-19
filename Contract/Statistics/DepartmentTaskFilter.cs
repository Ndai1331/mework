using System;
using Contract.Base;

namespace Contract.Statistics
{
    public class DepartmentTaskFilter : FilterBase
    {
        public Guid? DepartmentId { get; set; }

    }
}