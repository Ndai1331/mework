using System;
using Core.Enum;

namespace Contract.Campaigns
{
    public class SendNotificationDto
    {
        public  Guid NotificationTemplateId { get; set; }
        public  List<Guid>? RoleIds { get; set; }
        public  Guid CreatedBy { get; set; }
        public  PushNotificationType PushNotificationType { get; set; }
    }
}