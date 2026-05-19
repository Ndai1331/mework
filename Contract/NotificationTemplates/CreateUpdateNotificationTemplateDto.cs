using Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace Contract.NotificationTemplates
{
    public class CreateUpdateNotificationTemplateDto
    {
        public string Code { get; set; } = DateTime.Now.ToString("yyyyMMddHHmmss");
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int ODX { get; set; }
        public int NotificationType { get; set; }
        public Guid? PostId { get; set; }
        public string? UrlRef { get; set; }
        public Guid? ImageId { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsVisibled { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
