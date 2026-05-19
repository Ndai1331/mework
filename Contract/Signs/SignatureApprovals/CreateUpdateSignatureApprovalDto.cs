using Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace Contract.Signs.SignatureApprovals
{
    public class CreateUpdateSignatureApprovalDto
    {
        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        public int SignGroupId { get; set; }
        public string SignGroupName { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public string? Desc { get; set; }
        public DateTime ApprovalDate { get; set; }
        public DateTime? PreferredDate { get; set; }
        public string? MainContent { get; set; }
        public ApprovalProcess ApprovalProcess { get; set; }
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Draft;

        public string? FileName { get; set; }
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }

        public bool IsEdit { get; set; }

        public List<SignatureApprovalSignerDto> Signers { get; set; } = new List<SignatureApprovalSignerDto>();
        public List<ApprovalDiscussionDto> Discussions { get; set; } = new List<ApprovalDiscussionDto>();
        public List<SignatureApprovalReceiverDto> Receivers { get; set; } = new List<SignatureApprovalReceiverDto>();
        public List<SignatureApprovalAttachDto> AttachFiles { get; set; } = new List<SignatureApprovalAttachDto>();
        public List<SignatureApprovalDepartmentDto> Departments { get; set; } = new List<SignatureApprovalDepartmentDto>();

        public Guid? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Guid? ModifiedBy { get; set; }
    }
}
