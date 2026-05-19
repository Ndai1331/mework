using Contract.Base;
using Core.Enum;

namespace Contract.Signs.SignatureApprovals
{
    public class SignatureApprovalFilter : FilterPagingBase
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Note { get; set; }
        public string? MainContent { get; set; }
        
        public DateTime? ApprovalDate { get; set; }
        public DateTime? SignedDate { get; set; }

        public Guid? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public Guid? UserId { get; set; }
        public string? Fullname { get; set; }
        public int? SignGroupId { get; set; }
        public string? SignGroupName { get; set; }

        public ApprovalProcess? ApprovalProcess { get; set; }
        public ApprovalStatus? Status { get; set; }

        public Guid? SignerId { get; set; }
        public Guid? NotifierId { get; set; }

        public bool? IsExistByUserId { get; set; }
    }
}