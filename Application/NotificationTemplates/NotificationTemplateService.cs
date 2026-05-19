using Contract;
using Contract.NotificationTemplates;
using Core.Const;
using Core.Exceptions;
using Domain.NotificationTemplates;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.NotificationTemplates;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.NotificationTemplates
{
    public class NotificationTemplateService : ServiceBase, INotificationTemplateService, ITransientDependency
    {
        private readonly NotificationTemplateRepository _notificationTemplateRepository;

        public NotificationTemplateService(NotificationTemplateRepository notificationTemplateRepository)
        {
            _notificationTemplateRepository = notificationTemplateRepository;
        }

        public async Task<ApiResponseBase<NotificationTemplateDto>> CreateAsync(CreateUpdateNotificationTemplateDto input)
        {
            ApiResponseBase<NotificationTemplateDto> result = new ApiResponseBase<NotificationTemplateDto>();

            try
            {
                var entity = ObjectMapper.Map<NotificationTemplate>(input);

                await _notificationTemplateRepository.AddAsync(entity);

                result.Data = ObjectMapper.Map<NotificationTemplateDto>(entity);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<NotificationTemplateDto>> DeleteAsync(Guid id)
        {
            ApiResponseBase<NotificationTemplateDto> result = new ApiResponseBase<NotificationTemplateDto>();

            try
            {
                var entity = await _notificationTemplateRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.NotFound);

                entity.IsDeleted = true;

                await _notificationTemplateRepository.UpdateAsync(entity);

                result.Data = ObjectMapper.Map<NotificationTemplateDto>(entity);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListAsync(Expression<Func<NotificationTemplate, bool>>? expression = null)
        {
            ApiResponseBase<List<NotificationTemplateDto>> result = new ApiResponseBase<List<NotificationTemplateDto>>();

            try
            {
                List<NotificationTemplate> entities = new List<NotificationTemplate>();

                if (expression == null)
                    entities = await _notificationTemplateRepository
                        .GetQueryable()
                        .Include(x => x.Image)
                        .Where(x => x.IsDeleted == false)
                        .OrderBy(x => x.ODX)
                        .ThenByDescending(x => x.CreatedBy)
                        .ToListAsync();
                else
                    entities = await _notificationTemplateRepository
                        .GetQueryable()
                        .Include(x => x.Image)
                        .Where(expression)
                        .OrderBy(x => x.ODX)
                        .ThenByDescending(x => x.CreatedBy)
                        .ToListAsync();

                result.Data = ObjectMapper.Map<List<NotificationTemplate>, List<NotificationTemplateDto>>(entities);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<NotificationTemplateDto>>> GetListPagingAsync(NotificationTemplateFilterPagingDto filterPaging)
        {
            ApiResponseBase<List<NotificationTemplateDto>> result = new ApiResponseBase<List<NotificationTemplateDto>>();

            try
            {
                List<NotificationTemplate> entities = await _notificationTemplateRepository
                    .GetQueryable()
                    .Include(x => x.Image)
                    .Where(x => x.IsDeleted == false
                        && (
                            !string.IsNullOrEmpty(filterPaging.FilterText)
                            ? (
                                !string.IsNullOrEmpty(x.Title) && x.Title.Contains(filterPaging.FilterText) ||
                                !string.IsNullOrEmpty(x.Description) && x.Description.Contains(filterPaging.FilterText)
                            )
                            : true
                        )
                    )
                    .OrderBy(x => x.ODX)
                    .ThenByDescending(x => x.CreatedBy)
                    .Skip(filterPaging.Skip)
                    .Take(filterPaging.Take)
                    .ToListAsync();

                result.Data = ObjectMapper.Map<List<NotificationTemplate>, List<NotificationTemplateDto>>(entities);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<NotificationTemplateDto>> UpdateAsync(CreateUpdateNotificationTemplateDto input, Guid id)
        {
            ApiResponseBase<NotificationTemplateDto> result = new ApiResponseBase<NotificationTemplateDto>();

            try
            {
                var entity = await _notificationTemplateRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.NotFound);

                var notificationTemplate = ObjectMapper.Map(input, entity);

                await _notificationTemplateRepository.UpdateAsync(notificationTemplate);

                result.Data = ObjectMapper.Map<NotificationTemplateDto>(notificationTemplate);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}
