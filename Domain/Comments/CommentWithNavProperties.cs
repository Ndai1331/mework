using Domain.Identity.Users;

namespace Domain.Comments
{
    public class CommentWithNavProperties
    {
        public Comment Comment { get; set; }
        public UserIdentity User { get; set; }
    }
}