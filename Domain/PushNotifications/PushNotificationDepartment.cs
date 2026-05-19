namespace Domain.PushNotifications
{
    public class PushNotificationDepartment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PushNotificationId { get; set; }
        public PushNotification? PushNotification { get; set; }
        public Guid DepartmentId { get; set; }
    }
}