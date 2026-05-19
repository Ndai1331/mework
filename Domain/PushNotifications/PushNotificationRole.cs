namespace Domain.PushNotifications
{
    public class PushNotificationRole
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PushNotificationId { get; set; }
        public PushNotification? PushNotification { get; set; }
        public Guid RoleId { get; set; }
    }
}