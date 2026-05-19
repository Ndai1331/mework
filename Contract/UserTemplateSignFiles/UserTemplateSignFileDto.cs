namespace Contract.UserTemplateSignFiles
{
    public class UserTemplateSignFileDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? TemplateId { get; set; }
        public Guid? SignUserId { get; set; }
        public string? SignUserFullName { get; set; }
        public int Order { get; set; } = 1;
        public int X { get; set; } = 0;
        public int Y { get; set; } = 0;

        public string? XValue { get; set; } = "0";
        public string? YValue { get; set; } = "0";
        public int PageNumberSign { get; set; } = -1;
    }
}
