namespace Contract.Signs.SignatureApprovals
{
    public class SignatureApprovalDepartmentDto
    {
        public Guid Id { get; set; }
        public Guid ApprovalId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid? DepartmentParentCode { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }
}
