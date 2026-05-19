using Core.Enum;

namespace Contract.Signs.SignatureApprovals
{
    public class SignatureApprovalSignerDto
    {
        public Guid Id { get; set; }
        public int Index { get; set; } = 0;
        public Guid ApprovalId { get; set; }
        public Guid UserId { get; set; }
        public bool IsAddNew { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public bool IsDigSign { get; set; }
        public int ApprovalDay { get; set; }
        public DateTime ApprovalDeadline { get; set; }
        public ApproverAction Status { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public bool IsBaseSigner { get; set; } = false;
        public bool IsAllowAction { get; set; } = false;

        public TimeSpan RemainingTime
        {
            get
            {
                if (Status != ApproverAction.None)
                    return TimeSpan.FromSeconds(0);
                return ApprovalDeadline - (ApprovalDate ?? DateTime.Now);
            }
        }
    }
}
