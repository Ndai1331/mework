using Core.Enum;
using Domain.AppConfigs;
using Domain.Signs.SignGroups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignTemplates
{
    public class SignTemplate : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public new int Id { get; set; }
        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        public string? Note { get; set; }
        public bool IsActive { get; set; } = true;

        public int? SignGroupId { get; set; }
        public SignGroup? SignGroup { get; set; }

        [Required]
        public ApprovalProcess ApprovalProcess { get; set; }

        [MaxLength(250)]
        public string? FileName { get; set; }
        [MaxLength(50)]
        public string? Extentions { get; set; }
        public string? AbsolutePath { get; set; }
        public string? URL { get; set; }

        public bool IsEdit { get; set; } = false;
        public bool IsDeleted { get; set; } = false;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public List<SignTemplateDepartment> Departments { get; set; }
        public List<SignTemplateSigner> Signers { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    }
}
