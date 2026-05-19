using Core.Enum;

namespace Domain.PushNotifications
{
    public class PushNotification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public PushNotificationType PushNotificationType { set; get; }
        public Guid? TemplateId { get; set; }
        public Guid? EntityId { get; set; }
        public string? Entity { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public bool IsSentNotification { get; set; } = false;
        public List<PushNotificationRole>? Roles { get; set; }
        public List<PushNotificationDepartment>? Departments { get; set; }
        public List<PushNotificationUser>? Users { get; set; }
    }
}