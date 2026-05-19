using Contract;
using Contract.NotificationTemplates;
using Domain.NotificationTemplates;
using System.Linq.Expressions;
using WebClient.RequestHttp;

namespace WebClient.Service.NotificationTemplates
{
    public class NotificationTemplateService : INotificationTemplateService
    {
        public async Task<ApiResponseBase<NotificationTemplateDto>> CreateAsync(CreateUpdateNotificationTemplateDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<NotificationTemplateDto>>("notification-templates", input);
        }

        public async Task<ApiResponseBase<NotificationTemplateDto>> DeleteAsync(Guid id)
        {
            return await RequestClient.DeleteAPIAsync<ApiResponseBase<NotificationTemplateDto>>($"notification-templates/{id}");
        }

        public async Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListAsync(Expression<Func<NotificationTemplate, bool>>? expression = null)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<List<NotificationTemplateDto>>>("notification-templates");
        }

        public async Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListPagingAsync(NotificationTemplateFilterPagingDto filterPaging)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<List<NotificationTemplateDto>>>("notification-templates/filter", filterPaging);
        }

        public async Task<ApiResponseBase<NotificationTemplateDto>> UpdateAsync(CreateUpdateNotificationTemplateDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<NotificationTemplateDto>>($"notification-templates/{id}", input);
        }
    }
}
