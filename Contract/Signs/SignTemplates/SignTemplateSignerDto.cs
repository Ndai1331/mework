namespace Contract.Signs.SignTemplates
{
    public class SignTemplateSignerDto
    {
        public int Id { get; set; }
        public int Index { get; set; } = 0;
        public int SignTemplateId { get; set; }
        public Guid UserId { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public bool IsDigital { get; set; }
        public int Deadline { get; set; }
        public bool IsDelete { get; set; }
    }
}
