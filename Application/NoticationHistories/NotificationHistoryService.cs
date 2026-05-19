using Contract;
using Contract.NotificationHistories;
using Domain.NotificationsHistories;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.NotificationHistories;
using Volo.Abp.DependencyInjection;

namespace Application.NotificationHistories
{
    public class NotificationHistoryService : ServiceBase, INotificationHistoryService, ITransientDependency
    {
        private readonly NotificationHistoryRepository _notificationHistoryRepository;

        public NotificationHistoryService(NotificationHistoryRepository notificationHistoryRepository)
        {
            _notificationHistoryRepository = notificationHistoryRepository;
        }

        public async Task<ApiResponseBase<NotificationHistoryDto>> CreateAsync(CreateUpdateNotificationHistoryDto input)
        {
            ApiResponseBase<NotificationHistoryDto> result = new ApiResponseBase<NotificationHistoryDto>();

            try
            {
                var entity = ObjectMapper.Map<NotificationHistory>(input);

                await _notificationHistoryRepository.AddAsync(entity);

                result.Data = ObjectMapper.Map<NotificationHistoryDto>(entity);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
        public async Task<ApiResponseBase<List<NotificationHistoryDto>>> GetListPagingAsync(NotificationHistoryFilterPagingDto filterPaging)
        {
            ApiResponseBase<List<NotificationHistoryDto>> result = new ApiResponseBase<List<NotificationHistoryDto>>();

            try
            {
                List<NotificationHistory> entities = await _notificationHistoryRepository
                    .GetQueryable().
                    Include(x=>x.NotificationTemplate)
                    .Where(x => (
                            !string.IsNullOrEmpty(filterPaging.FilterText)
                            ? (
                                !string.IsNullOrEmpty(x.NotificationTemplate.Title) && x.NotificationTemplate.Title.Contains(filterPaging.FilterText)
                            )
                            : true
                        )
                    )
                    .OrderByDescending(x => x.SendDate)
                    .Skip(filterPaging.Skip)
                    .Take(filterPaging.Take)
                    .ToListAsync();

                result.Data = ObjectMapper.Map<List<NotificationHistory>, List<NotificationHistoryDto>>(entities);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}
