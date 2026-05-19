using System;
using Contract.Base;

namespace Contract.UserReviews
{
    public class UserReviewFilter : FilterPagingBase
    {
        public string? ReviewerFullName { set; get; }
        public string?  ReviewerPhone { set; get; }
        public string?  Note { set; get; }
        public string?  AttachedImageURL { set; get; }
        public string?  UserFullName { set; get; }
        public Core.Enum.LevelSatisfactionType? LevelSatisfactionType { set; get; }
        public Guid? UserId { get; set; }
    }
}