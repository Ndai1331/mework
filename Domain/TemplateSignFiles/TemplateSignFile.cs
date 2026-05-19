using Domain.Identity.Users;
using Domain.UserTemplateSignFiles;

namespace Domain.TemplateSignFiles
{
    public class TemplateSignFile
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? CreatedBy { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string UrlFile { get; set; } = string.Empty;

        public bool IsDeleted { get; set; } = false;
        public User? CreatedUser { get; set; }

        public virtual ICollection<UserTemplateSignFile>? UserTemplateSignFiles { set; get; }
    }
}
