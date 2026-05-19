using Core.Enum;
using Domain.AppConfigs;
using Domain.NotificationsHistories;
using Domain.StaticFiles;

namespace Domain.NotificationTemplates
{
    public class NotificationTemplate : BaseEntity
    {
        public string Code { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int ODX { get; set; }
        public MarketingNotificationType NotificationType { get; set; }
        public Guid? PostId { get; set; }
        public string? UrlRef { get; set; }
        public Guid? ImageId { get; set; }
        public StaticFile Image { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsVisibled { get; set; }

        public List<NotificationHistory> NotificationHistories { get; set; }

    }
}