using Domain.Identity.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Signs.SignTemplates
{
    public class SignTemplateSigner
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public int SignTemplateId { get; set; }
        public SignTemplate? SignTemplate { get; set; }
        [Required]
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public bool IsDigital { get; set; }
        public int Deadline { get; set; }
        public int Index { get; set; } = 0;
    }
}
