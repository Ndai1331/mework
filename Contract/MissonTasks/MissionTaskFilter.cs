using Contract.Base;
using Core.Enum;

namespace Contract.MissonTasks
{
    public class MissionTaskFilter : FilterBase
    {
        public PriorityType? Priority { get; set; } = null;
        public TaskStatusType? StatusType { get; set; } =  null;
    }
}