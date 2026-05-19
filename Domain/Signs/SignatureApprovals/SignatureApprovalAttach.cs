using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignatureApprovals
{
    public class SignatureApprovalAttach
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid ApprovalId { get; set; }
        public SignatureApproval? Approval { get; set; }
        public string? FileName { get; set; }
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }
    }
}
