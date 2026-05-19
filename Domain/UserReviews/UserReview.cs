using System;
using Core.Enum;
using Domain.Identity.Users;

namespace Domain.UserReviews
{
    public class UserReview
    {
        public Guid Id { get; set; }
        public Guid? ReviewerId { get; set; }
        public Guid ReviewedPersonId { get; set; }
        
        public string? Note { get; set; }
        public LevelSatisfactionType LevelSatisfaction { get; set; } = LevelSatisfactionType.Fair;
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public string? AttachedImageURL { get; set; }
        public User? Reviewer { get; set; }
        public User ReviewedPerson { get; set; }
        public string? ReviewerFullName { get; set; }
        public DateTime? ReviewDate { get; set; } = DateTime.Now;
        public string? ReviewerPhone { get; set; }
    }
}