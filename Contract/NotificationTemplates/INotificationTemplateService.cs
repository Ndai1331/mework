using Domain.NotificationTemplates;
using System.Linq.Expressions;

namespace Contract.NotificationTemplates
{
    public interface INotificationTemplateService
    {
        Task<ApiResponseBase<NotificationTemplateDto>> CreateAsync(CreateUpdateNotificationTemplateDto input);
        Task<ApiResponseBase<NotificationTemplateDto>> UpdateAsync(CreateUpdateNotificationTemplateDto input, Guid id);
        Task<ApiResponseBase<NotificationTemplateDto>> DeleteAsync(Guid id);

        Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListAsync(Expression<Func<NotificationTemplate, bool>>? expression = null);
        Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListPagingAsync(NotificationTemplateFilterPagingDto filterPaging);
    }
}
