using Core.Enum;
using Domain.AppConfigs;
using Domain.Identity.Users;
using Domain.Signs.SignGroups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignatureApprovals
{
    public class SignatureApproval : BaseEntity
    {
        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        public int SignGroupId { get; set; }
        public SignGroup? SignGroup { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public string? Desc { get; set; }
        [Required]
        public DateTime ApprovalDate { get; set; }
        public DateTime? PreferredDate { get; set; }
        public DateTime? SignedDate { get; set; }
        public string? MainContent { get; set; }
        [Required]
        public ApprovalProcess ApprovalProcess { get; set; }
        public ApprovalStatus Status { get; set; }
        public bool IsDelete { get; set; }
        public bool IsEdit { get; set; }

        [MaxLength(250)]
        public string? FileName { get; set; }
        [MaxLength(50)]
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }

        public string? AbsolutePdfPath { get; set; }
        public string? URLPdf { get; set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public List<ApprovalDiscussion> Discussions { get; set; }
        public List<SignatureApprovalDepartment> Departments { get; set; }
        public List<SignatureApprovalSigner> Signers { get; set; }
        public List<SignatureApprovalReceiver> Receivers { get; set; }
        public List<SignatureApprovalAttach> AttachFiles { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    }
}
