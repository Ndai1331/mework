using Contract.Identity.UserManager;
using Core.Enum;

namespace Contract.Firebases
{
    public class PushNotificationDto
    {
        public UserFilterPagingModel? FilterUser  { get; set; }
        public Guid? TemplateId { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public NotificationType? Type { get; set; }
        public PushNotificationType? PushNotificationType { get; set; }
        public Guid? DocumentFileId { get; set; }
        public Guid? DestinationCode { get; set; }
        public bool Status { get; set; }
        public string? BearerToken { get; set; }
        public DateTime SentDate { get; set; }
        

    }
}
