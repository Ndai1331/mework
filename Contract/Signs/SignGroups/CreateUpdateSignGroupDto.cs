using System.ComponentModel.DataAnnotations;

namespace Contract.Signs.SignGroups
{
    public class CreateUpdateSignGroupDto
    {
        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;
        [Required, MaxLength(250)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(250)]
        public string? Note { get; set; }
        public bool IsActive { get; set; } = true;

        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
