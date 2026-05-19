using Application.Identity.UserManager;
using Contract;
using Contract.SigningFiles;
using Contract.TemplateSignFiles;
using Contract.UserReviews;
using Contract.UserTemplateSignFiles;
using Domain.TemplateSignFiles;
using Domain.UserReviews;
using Domain.UserTemplateSignFiles;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using SqlServ4r.Repository.TemplateSignFiles;
using SqlServ4r.Repository.UserTemplateSignFiles;
using Volo.Abp.DependencyInjection;

namespace Application.TemplateSignFiles
{
    public class TemplateSignFileService
        : ServiceBase,
            ITemplateSignFileService,
            ITransientDependency
    {
        private readonly UserTemplateSignFileRepository _userTemplateSignFileRepository;
        private readonly TemplateSignFileRepository _templateSignFileRepository;
        private readonly UserManagerService _userManagerService;

        public TemplateSignFileService(
            UserTemplateSignFileRepository userTemplateSignFileRepository,
            TemplateSignFileRepository templateSignFileRepository,
            UserManagerService userManagerService
        )
        {
            _userTemplateSignFileRepository = userTemplateSignFileRepository;
            _templateSignFileRepository = templateSignFileRepository;
            _userManagerService = userManagerService;
        }

        public async Task<ApiResponseBase<bool>> CreateAsync(TemplateSignFileRequest req)
        {
            ApiResponseBase<bool> result = new ApiResponseBase<bool>();
            try
            {
                var entities = ObjectMapper.Map<TemplateSignFileRequest, TemplateSignFile>(req);
                var listUserTemplate =
                    req.UserTemplateSignFiles != null
                        ? ObjectMapper.Map<
                            List<UserTemplateSignFileDto>,
                            List<UserTemplateSignFile>
                        >(req.UserTemplateSignFiles)
                        : null;
                entities.UserTemplateSignFiles = listUserTemplate;
                await _templateSignFileRepository.AddAsync(entities);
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

        public async Task<ApiResponseBase<TemplateSignFileWithNavigationPropertiesDto>> GetById(
            Guid id
        )
        {
            ApiResponseBase<TemplateSignFileWithNavigationPropertiesDto> result =
                new ApiResponseBase<TemplateSignFileWithNavigationPropertiesDto>();
            try
            {
                var data = await _templateSignFileRepository
                    .GetQueryable()
                    .Include(x => x.UserTemplateSignFiles)
                    .AsQueryable()
                    .Where(x => !x.IsDeleted && x.Id == id)
                    .FirstOrDefaultAsync();

                if (data != null)
                {
                    data.UserTemplateSignFiles =
                        data.UserTemplateSignFiles != null
                            ? data.UserTemplateSignFiles.OrderBy(x => x.Order).ToList()
                            : null;

                    result.Data = new TemplateSignFileWithNavigationPropertiesDto();
                    result.Data.TemplateSignFile = ObjectMapper.Map<
                        TemplateSignFile,
                        TemplateSignFileDto
                    >(data);
                    result.Data.UserTemplateSignFiles =
                        data.UserTemplateSignFiles != null
                            ? ObjectMapper.Map<
                                List<UserTemplateSignFile>,
                                List<UserTemplateSignFileDto>
                            >(data.UserTemplateSignFiles.ToList())
                            : null;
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

        public async Task<ApiResponseBase<List<TemplateSignFileDto>>> GetListAsync(
            TemplateSignFilePagingDto req
        )
        {
            ApiResponseBase<List<TemplateSignFileDto>> result =
                new ApiResponseBase<List<TemplateSignFileDto>>();
            try
            {
                List<TemplateSignFile> entities = new List<TemplateSignFile>();
                var query = _templateSignFileRepository
                    .GetQueryable()
                    .Include(x => x.UserTemplateSignFiles)
                    .AsQueryable()
                    .Where(x =>
                        !x.IsDeleted
                        && (
                            !string.IsNullOrEmpty(req.Code)
                                ? x.Code.Contains(req.Code.Trim())
                                : true
                        )
                        && (
                            !string.IsNullOrEmpty(req.Name)
                                ? x.Name.Contains(req.Name.Trim())
                                : true
                        )
                    );

                if (req.CreateById.HasValue && req.CreateById.Value != Guid.Empty)
                {
                    query = query.Where(x => x.CreatedBy == req.CreateById.Value);
                }

                result.TotalItems = query.Count();

                if (req.Take > 0)
                {
                    entities = await query.Skip(req.Skip).Take(req.Take).ToListAsync();
                }
                else
                {
                    entities = await query.ToListAsync();
                }

                result.Data = ObjectMapper.Map<List<TemplateSignFile>, List<TemplateSignFileDto>>(
                    entities
                );
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(TemplateSignFileRequest req)
        {
            ApiResponseBase<bool> result = new ApiResponseBase<bool>();
            try
            {
                if (req.Id.HasValue)
                {
                    var entity = await _templateSignFileRepository.GetQueryable()
                    .Include(x => x.UserTemplateSignFiles)
                    .AsQueryable().FirstOrDefaultAsync(x =>
                        x.Id == req.Id.Value
                    );
                    if (entity != null)
                    {

                        if (entity.UserTemplateSignFiles != null && entity.UserTemplateSignFiles.Count > 0)
                        {
                            _userTemplateSignFileRepository.RemoveRange(entity.UserTemplateSignFiles);
                             _userTemplateSignFileRepository.SaveAsync();
                        }

                        entity.Code = req.Code;
                        entity.Name = req.Name;
                        entity.UrlFile = req.UrlFile;
                        var listUserTemplate =
                            req.UserTemplateSignFiles != null
                                ? ObjectMapper.Map<
                                    List<UserTemplateSignFileDto>,
                                    List<UserTemplateSignFile>
                                >(req.UserTemplateSignFiles)
                                : null;

                        foreach(var item in listUserTemplate)
                        {
                            item.TemplateId = entity.Id;
                        }
                        await _userTemplateSignFileRepository.AddRangeAsync(listUserTemplate);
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
