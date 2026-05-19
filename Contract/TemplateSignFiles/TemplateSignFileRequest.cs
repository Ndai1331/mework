using System.ComponentModel.DataAnnotations;
using Contract.UserTemplateSignFiles;

namespace Contract.TemplateSignFiles
{
    public class TemplateSignFileRequest
    {
        public Guid? Id { get; set; }
        public Guid? CreateBy { get; set; }

        public string Code { get; set; } = string.Empty;
        public string UrlFile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        public List<UserTemplateSignFileDto> UserTemplateSignFiles { set; get; } = new List<UserTemplateSignFileDto>();
    }
}
