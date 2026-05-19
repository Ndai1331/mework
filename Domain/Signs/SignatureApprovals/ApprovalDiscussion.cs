using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations;

namespace Domain.Signs.SignatureApprovals
{
    public class ApprovalDiscussion
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid ApprovalId { get; set; }
        public SignatureApproval? Approval { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public string? Comment { get; set; }
        public DateTime CommentDate { get; set; }
        public bool IsDelete { get; set; }
    }
}
