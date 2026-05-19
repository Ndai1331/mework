using Core.Enum;

namespace Contract.Signs.SignTemplates
{
    public class SignTemplateDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public int SignGroupId { get; set; }
        public string SignGroupName { get; set; } = string.Empty;
        public ApprovalProcess ApprovalProcess { get; set; }

        public bool IsEdit { get; set; }

        public List<SignTemplateSignerDto>? Signers { get; set; }
        public List<SignTemplateDepartmentDto>? Departments { get; set; }

        public string DepartmentName
        {
            get
            {
                if (Departments == null || !Departments.Any())
                    return string.Empty;

                return string.Join("; ", Departments.Select(x => x.DepartmentName));
            }
        }

        public string? FileName { get; set; }
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }
    }
}
