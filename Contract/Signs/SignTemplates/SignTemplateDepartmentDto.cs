namespace Contract.Signs.SignTemplates
{
    public class SignTemplateDepartmentDto
    {
        public int Id { get; set; }
        public int SignTemplateId { get; set; }
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }
}
