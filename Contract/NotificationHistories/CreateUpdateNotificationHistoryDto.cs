namespace Contract.NotificationHistories
{
    public class CreateUpdateNotificationHistoryDto
    {
        public Guid? NotificationTemplateId { get; set; }
        public Guid? UserId { get; set; }
        public DateTime SendDate { get; set; }
        public bool Status { get; set; }
    }
}
