using Core.Enum;
using Domain.Identity.Users;
using Domain.NotificationTemplates;

namespace Domain.NotificationsHistories
{
    public class NotificationHistory 
    {
        public Guid Id { set; get; }
        public Guid? NotificationTemplateId { get; set; }
        public NotificationTemplate? NotificationTemplate { get; set; }
        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public DateTime SendDate { get; set; }
        public bool Status { get; set; }
        public string Content { get; set; }
        public string Title { get; set; }
        public NotificationType? Type { get; set; }
        public PushNotificationType? PushNotificationType { get; set; }
    }
}