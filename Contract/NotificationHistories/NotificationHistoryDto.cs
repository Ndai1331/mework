namespace Contract.NotificationHistories
{
    public class NotificationHistoryDto
    {
        public Guid Id { get; set; }
        public string TemplateTitle { set; get; } = string.Empty;
        public Guid? NotificationTemplateId { get; set; }
        public Guid? UserId { get; set; }
        public string UserFullName { set; get; } = string.Empty;
        public DateTime SendDate { get; set; }
        public bool Status { get; set; }
    }
}
