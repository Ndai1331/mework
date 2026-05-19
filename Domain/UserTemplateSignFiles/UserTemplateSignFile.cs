using System.ComponentModel.DataAnnotations.Schema;
using Domain.Identity.Users;
using Domain.TemplateSignFiles;

namespace Domain.UserTemplateSignFiles
{

    public class UserTemplateSignFile
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int Order { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int PageNumberSign { get; set; }


        public Guid? TemplateId { get; set; }
        public Guid? SignUserId { get; set; }
        [ForeignKey("TemplateId")]
        public TemplateSignFile? TemplateSignFile { get; set; }
        [ForeignKey("SignUserId")]
        public User? SignUser { get; set; }

    }
}
