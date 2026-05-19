using System;
using Core.Enum;

namespace Contract.UserReviews
{
    public class CreateUpdateUserReviewDto
    {
        public Guid? ReviewerId { get; set; }
        public Guid? ReviewedPersonId { get; set; }
        public string? Note { get; set; }
        public LevelSatisfactionType LevelSatisfaction { get; set; } = LevelSatisfactionType.Fair;
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public string? AttachedImageURL { get; set; }
        
        public string? ReviewerFullName { get; set; }
        public DateTime? ReviewDate { get; set; } = DateTime.Now;
        public string? ReviewerPhone { get; set; }
    }
}