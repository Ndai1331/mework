using Domain.AppConfigs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignGroups
{
    public class SignGroup : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public new int Id { get; set; }
        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(250)]
        public string? Note { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
