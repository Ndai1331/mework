using Core.Enum;

namespace Contract.NotificationTemplates
{
    public class NotificationTemplateDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int ODX { get; set; }
        public MarketingNotificationType NotificationType { get; set; }
        public Guid? PostId { get; set; }
        public string? UrlRef { get; set; }
        public Guid? ImageId { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsVisibled { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
