using Application.Identity.UserManager;
using Contract;
using Contract.ProjectTemplates;
using Domain.ProjectTemplates;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.ProjectTemplates;
using Volo.Abp.DependencyInjection;

namespace Application.ProjectTemplates
{
    public class ProjectTemplateService : ServiceBase, IProjectTemplateService, ITransientDependency
    {
        private readonly ProjectTemplateRepository _templateSignFileRepository;
        private readonly UserManagerService _userManagerService;

        public ProjectTemplateService(
            ProjectTemplateRepository templateSignFileRepository,
            UserManagerService userManagerService
        )
        {
            _templateSignFileRepository = templateSignFileRepository;
            _userManagerService = userManagerService;
        }

        public async Task<ApiResponseBase<Guid>> CreateAsync(ProjectTemplateRequest req)
        {
            ApiResponseBase<Guid> result = new ApiResponseBase<Guid>();
            try
            {
                var entity = ObjectMapper.Map<ProjectTemplateRequest, ProjectTemplate>(req);
                entity.CreatedDate = DateTime.Now;
                await _templateSignFileRepository.AddAsync(entity);
                result.Data = entity.Id;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<bool>> DeleteAsync(Guid id)
        {
            ApiResponseBase<bool> result = new ApiResponseBase<bool>();
            try
            {
                var entity = await _templateSignFileRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (entity != null)
                {
                    entity.IsDeleted = true;
                    await _templateSignFileRepository.UpdateAsync(entity);
                }
                else
                {
                    result.Message = "Entity not found!";
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<ProjectTemplateDto>> GetById(Guid id)
        {
            ApiResponseBase<ProjectTemplateDto> result = new ApiResponseBase<ProjectTemplateDto>();
            try
            {
                var data = await _templateSignFileRepository
                    .GetQueryable()
                    .AsQueryable()
                    .Where(x => !x.IsDeleted && x.Id == id)
                    .FirstOrDefaultAsync();

                if (data != null)
                {
                    result.Data = new ProjectTemplateDto();
                    result.Data = ObjectMapper.Map<ProjectTemplate, ProjectTemplateDto>(data);
                }
                else
                {
                    result.Message = "Entity not found!";
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<List<ProjectTemplateDto>>> GetListAsync(
            ProjectTemplatePagingDto req
        )
        {
            ApiResponseBase<List<ProjectTemplateDto>> result =
                new ApiResponseBase<List<ProjectTemplateDto>>();
            try
            {
                List<ProjectTemplate> entities = new List<ProjectTemplate>();
                var query = _templateSignFileRepository
                    .GetQueryable()
                    .AsQueryable()
                    .Where(x =>
                        !x.IsDeleted
                        && (
                            !string.IsNullOrEmpty(req.ProjectName)
                                ? x.ProjectName.Contains(req.ProjectName.Trim())
                                : true
                        )
                        && (
                            !string.IsNullOrEmpty(req.Note)
                                ? x.Note.Contains(req.Note.Trim())
                                : true
                        )
                    )
                    .WhereIf(
                        req.StartDay.HasValue && req.EndDay.HasValue,
                        x => x.CreatedDate >= req.StartDay && x.CreatedDate <= req.EndDay
                    )
                    .WhereIf(
                        !string.IsNullOrEmpty(req.FilterText),
                        x =>
                            x.ProjectName.Contains(req.FilterText)
                            || x.Note.Contains(req.FilterText)
                    )
                    .WhereIf(req.Priority.HasValue, x => x.Priority == req.Priority)
                    .WhereIf(req.StatusType.HasValue, x => x.ProjectStatusType == req.StatusType);

                if (req.CreateById.HasValue && req.CreateById.Value != Guid.Empty)
                {
                    query = query.Where(x => x.CreatedByUserId == req.CreateById.Value);
                }

                result.TotalItems = query.Count();

                if (req.Take > 0)
                {
                    entities = await query
                        .OrderBy(x => x.CreatedDate)
                        .Skip(req.Skip)
                        .Take(req.Take)
                        .ToListAsync();
                }
                else
                {
                    entities = await query.OrderBy(x => x.CreatedDate).ToListAsync();
                }

                result.Data = ObjectMapper.Map<List<ProjectTemplate>, List<ProjectTemplateDto>>(
                    entities
                );
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(ProjectTemplateRequest req)
        {
            ApiResponseBase<bool> result = new ApiResponseBase<bool>();
            try
            {
                if (req.Id.HasValue)
                {
                    var entity = await _templateSignFileRepository.FirstOrDefaultAsync(x =>
                        x.Id == req.Id.Value
                    );
                    if (entity != null)
                    {
                        req.CreatedDate = entity.CreatedDate;
                        entity = ObjectMapper.Map<ProjectTemplateRequest, ProjectTemplate>(req);
                        await _templateSignFileRepository.UpdateAsync(entity);
                    }
                    else
                    {
                        result.Message = "Entity not found!";
                    }
                }
                else
                {
                    result.Message = "Id not found!";
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
