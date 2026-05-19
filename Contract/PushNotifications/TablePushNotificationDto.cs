using System;
using Core.Enum;

namespace Contract.PushNotifications
{
	public class TablePushNotificationDto
	{
        public Guid Id { get; set; } = Guid.NewGuid();
        public PushNotificationType PushNotificationType { set; get; }
        public Guid? TemplateId { get; set; }
        public Guid? EntityId { get; set; }
        public string? Entity { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public bool IsSentNotification { get; set; } = false;
        public List<Guid>? Roles { get; set; }
        public List<Guid>? Departments { get; set; }
        public List<Guid>? Users { get; set; }
    }
}

