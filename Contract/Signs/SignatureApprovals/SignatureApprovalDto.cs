using Core.Enum;

namespace Contract.Signs.SignatureApprovals
{
    public class SignatureApprovalDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int SignGroupId { get; set; }
        public string SignGroupName { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public string Desc { get; set; } = string.Empty;
        public DateTime ApprovalDate { get; set; }
        public DateTime? PreferredDate { get; set; }
        public string MainContent { get; set; } = string.Empty;
        public ApprovalProcess ApprovalProcess { get; set; }
        public ApprovalStatus Status { get; set; }
        public bool IsDelete { get; set; }
        public bool IsEdit { get; set; }

        public DateTime? SignedDate { get; set; }

        public string? FileName { get; set; }
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }

        public string? AbsolutePdfPath { get; set; }
        public string? URLPdf { get; set; }

        public bool IsProcessing
        {
            get
            {
                if (Status == ApprovalStatus.Returned || Status == ApprovalStatus.Draft || Signers == null || !Signers.Any())
                {
                    return false;
                }

                return Signers.Any(x => !x.IsDeleted && x.Status != ApproverAction.None);
            }
        }

        public string DepartmentName
        {
            get
            {
                if (Departments == null || !Departments.Any())
                {
                    return string.Empty;
                }

                return string.Join("; ", Departments.Select(x => x.DepartmentName));
            }
        }

        public bool IsProcessed(Guid userId)
        {
            if (Status != ApprovalStatus.Pending || Signers == null || !Signers.Any())
            {
                return false;
            }

            return Signers.Any(c => !c.IsDeleted && c.UserId == userId && c.Status != ApproverAction.None);
        }

        public bool IsNeedProcess(Guid userId)
        {
            if (Status != ApprovalStatus.Pending || Signers == null || !Signers.Any())
            {
                return false;
            }

            if (ApprovalProcess == ApprovalProcess.SequenceApprover)
            {
                var index = Signers.Where(c => !c.IsDeleted).ToList().FindIndex(c => c.UserId == userId);
                if (index == -1)
                {
                    return false;
                }

                if (Signers[index].Status != ApproverAction.None)
                    return false;

                if (index == 0)
                    return true;

                if (Signers[index - 1].Status == ApproverAction.Approve)
                    return true;
            }

            return Signers.Any(c => !c.IsDeleted && c.UserId == userId && c.Status == ApproverAction.None);
        }

        public string AllSigner
        {
            get
            {
                if (Signers == null || !Signers.Any())
                {
                    return string.Empty;
                }

                var signers = Signers.Where(c => !c.IsDeleted && c.Status != ApproverAction.Forward).ToList();
                if (signers == null || !signers.Any())
                {
                    return string.Empty;
                }

                if (ApprovalProcess == ApprovalProcess.SequenceApprover)
                {
                    return string.Join(" > ", signers.OrderBy(c => c.Index).Select((c, i) =>
                    {
                        if (c.Status == ApproverAction.Approve)
                        {
                            return $"<b>{c.Fullname}</b>";
                        }

                        return c.Fullname;
                    }));
                }

                if (ApprovalProcess == ApprovalProcess.OnlyOneApprover && Status == ApprovalStatus.Approved)
                {
                    return $"<b>{signers.FirstOrDefault(c => c.Status == ApproverAction.Approve)?.Fullname}</b>";
                }

                return string.Join("; ", signers.OrderBy(c => c.Index).Select(x => x.Status == ApproverAction.Approve ? $"<b>{x.Fullname}</b>" : x.Fullname));
            }
        }

        public List<SignatureApprovalDepartmentDto>? Departments { get; set; }
        public List<SignatureApprovalSignerDto>? Signers { get; set; }
        public List<SignatureApprovalReceiverDto>? Receivers { get; set; }
        public List<SignatureApprovalAttachDto>? AttachFiles { get; set; }
        public List<ApprovalDiscussionDto>? Discussions { get; set; }
    }
}
