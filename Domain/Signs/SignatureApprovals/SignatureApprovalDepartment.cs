using Domain.Departments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignatureApprovals
{
    public class SignatureApprovalDepartment
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid ApprovalId { get; set; }
        public SignatureApproval? Approval { get; set; }
        [Required]
        public Guid DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
