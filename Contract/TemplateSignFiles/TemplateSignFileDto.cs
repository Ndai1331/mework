using Contract.UserTemplateSignFiles;

namespace Contract.TemplateSignFiles
{
    public class TemplateSignFileDto
    {
        public Guid Id { get; set; } 
        public Guid? CreatedBy { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? UrlFile { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public bool IsDeleted { get; set; }
    }


    public class TemplateSignFileWithNavigationPropertiesDto
    {
        public List<UserTemplateSignFileDto>? UserTemplateSignFiles { get; set; }
        public TemplateSignFileDto TemplateSignFile { get; set; } 
    }
}
