using Contract.Identity.UserManager;

namespace Contract.Comments
{
    public class CommentWithNavPropertiesDto
    {
        public CommentDto Comment { get; set; }
        public UserIdentityDto User { get; set; }
    }
}