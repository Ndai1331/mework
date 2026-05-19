namespace Domain.PushNotifications
{
    public class PushNotificationUser
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PushNotificationId { get; set; }
        public PushNotification? PushNotification { get; set; }
        public Guid UserId { get; set; }
    }
}