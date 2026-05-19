using Core.Enum;
using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignatureApprovals
{
    public class SignatureApprovalReceiver
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid ApprovalId { get; set; }
        public SignatureApproval? Approval { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public ReceiverType Type { get; set; }
    }
}
