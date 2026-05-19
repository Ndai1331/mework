using Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace Contract.Signs.SignTemplates
{
    public class CreateUpdateSignTemplateDto
    {
        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public int SignGroupId { get; set; }
        public string SignGroupName { get; set; } = string.Empty;
        public ApprovalProcess ApprovalProcess { get; set; } = ApprovalProcess.AllApprover;

        public bool IsEdit { get; set; }

        public List<SignTemplateSignerDto> Signers { get; set; } = new List<SignTemplateSignerDto>();
        public List<SignTemplateDepartmentDto> Departments { get; set; } = new List<SignTemplateDepartmentDto>();

        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }


        [MaxLength(250)]
        public string? FileName { get; set; }
        [MaxLength(100)]
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }
    }
}
