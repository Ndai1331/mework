using Contract.Identity.UserManager;

namespace Contract.UserReviews
{
    public class UserReviewWithNavigationPropertiesDto
    {
        public UserReviewDto UserReview { get; set; } 
        public UserIdentityDto Reviewer { get; set; }
        public UserIdentityDto ReviewedPerson { get; set; }

    }
}