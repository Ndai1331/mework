using Core.Enum;
using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations;

namespace Domain.Signs.SignatureApprovals
{
    public class SignatureApprovalSigner
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid ApprovalId { get; set; }
        public SignatureApproval? Approval { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public bool IsDigSign { get; set; } = false;
        public int ApprovalDay { get; set; } = 0;
        public DateTime ApprovalDeadline { get; set; }
        public ApproverAction Status { get; set; }
        public DateTime? ApprovalDate { get; set; }
        [MaxLength(500)]
        public string? Note { get; set; }
        public int Index { get; set; } = 0;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public bool IsBaseSigner { get; set; } = false;
    }
}
