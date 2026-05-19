using System;
using Contract.Base;

namespace Contract.Comments
{
    public class CommentFilter : FilterBase
    {
        public Guid? DestinationId { get; set; }
    }
}