using Domain.Departments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignTemplates
{
    public class SignTemplateDepartment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public int SignTemplateId { get; set; }
        public SignTemplate? SignTemplate { get; set; }
        [Required]
        public Guid DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
