using Domain.Identity.Users;

namespace Domain.UserReviews
{
    public class UserReviewWithNavigationProperties
    {
        public UserReview UserReview { get; set; } 
        public UserIdentity? Reviewer { get; set; }
        public UserIdentity ReviewedPerson { get; set; }

    }
}