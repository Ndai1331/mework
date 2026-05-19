using Core.Enum;

namespace Contract.Signs.SignatureApprovals
{
    public class SignatureApprovalReceiverDto
    {
        public Guid Id { get; set; }
        public Guid ApprovalId { get; set; }
        public Guid UserId { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public ReceiverType Type { get; set; }
    }
}
