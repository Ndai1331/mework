using Contract;
using Contract.TaskTemplates;
using Domain.TaskTemplates;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Files;
using SqlServ4r.Repository.ProjectTemplates;
using SqlServ4r.Repository.TaskTemplates;
using Volo.Abp.DependencyInjection;

namespace Application.TaskTemplates
{
    public class TaskTemplateService : ServiceBase, ITaskTemplateService, ITransientDependency
    {
        private readonly ProjectTemplateRepository _projectTemplateRepository;
        private readonly TaskTemplateRepository _taskTemplateRepository;
        private readonly StaticFileRepository _fileRepository;

        public TaskTemplateService(
            ProjectTemplateRepository projectTemplateRepository,
            TaskTemplateRepository taskTemplateRepository,
            StaticFileRepository fileRepository
        )
        {
            _projectTemplateRepository = projectTemplateRepository;
            _taskTemplateRepository = taskTemplateRepository;
            _fileRepository = fileRepository;
        }

        public async Task<ApiResponseBase<Guid>> CreateAsync(TaskTemplateRequest req)
        {
            ApiResponseBase<Guid> result = new ApiResponseBase<Guid>();
            try
            {
                var entity = ObjectMapper.Map<TaskTemplateRequest, TaskTemplate>(req);
                await _taskTemplateRepository.AddAsync(entity);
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
                var entity = await _taskTemplateRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (entity != null)
                {
                    _taskTemplateRepository.Remove(entity);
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

        public async Task<ApiResponseBase<TaskTemplateDto>> GetById(Guid id)
        {
            ApiResponseBase<TaskTemplateDto> result = new ApiResponseBase<TaskTemplateDto>();
            try
            {
                var query = (
                    from task in _taskTemplateRepository.GetQueryable().AsQueryable()
                    join project in _projectTemplateRepository.GetQueryable().AsQueryable()
                        on task.ProjectTemplateId equals project.Id

                    join file in _fileRepository.GetQueryable().AsQueryable()
                        on task.FileId equals file.Id
                        into inFile
                    from file in inFile.DefaultIfEmpty()

                    where !project.IsDeleted && task.Id == id
                    select new TaskTemplateDto
                    {
                        Id = task.Id,
                        FileId = task.FileId,
                        ProjectTemplateId = task.ProjectTemplateId,
                        ProjectName = project.ProjectName,
                        TaskName = task.TaskName,
                        Note = task.Note,
                        TotalDay = task.TotalDay,
                        TaskStatusType = task.TaskStatusType,
                        Priority = task.Priority,
                        TaskTemplateMemberIds = task.TaskTemplateMemberIds,
                        FileName = file == null ? String.Empty : file.Name
                    }
                );

                result.Data = await query.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<List<TaskTemplateDto>>> GetByProjectId(Guid projectId)
        {
            ApiResponseBase<List<TaskTemplateDto>> result =
                new ApiResponseBase<List<TaskTemplateDto>>();
            try
            {
                var query = (
                    from task in _taskTemplateRepository.GetQueryable().AsQueryable()
                    join project in _projectTemplateRepository.GetQueryable().AsQueryable()
                        on task.ProjectTemplateId equals project.Id

                    join file in _fileRepository.GetQueryable().AsQueryable()
                        on task.FileId equals file.Id
                        into inFile
                    from file in inFile.DefaultIfEmpty()

                    where !project.IsDeleted && task.ProjectTemplateId == projectId
                    orderby project.CreatedDate, task.CreatedDate descending

                    select new TaskTemplateDto
                    {
                        Id = task.Id,
                        FileId = task.FileId,
                        ProjectTemplateId = task.ProjectTemplateId,
                        ProjectName = project.ProjectName,
                        TaskName = task.TaskName,
                        Note = task.Note,
                        TotalDay = task.TotalDay,
                        TaskStatusType = task.TaskStatusType,
                        Priority = task.Priority,
                        TaskTemplateMemberIds = task.TaskTemplateMemberIds,
                        FileName = file == null ? String.Empty : file.Name
                    }
                );

                result.TotalItems = query.Count();
                result.Data = await query.ToListAsync();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<List<TaskTemplateDto>>> GetListAsync(
            TaskTemplatePagingDto req
        )
        {
            ApiResponseBase<List<TaskTemplateDto>> result =
                new ApiResponseBase<List<TaskTemplateDto>>();
            try
            {
                List<TaskTemplateDto> entities = new List<TaskTemplateDto>();
                var query = (
                    from task in _taskTemplateRepository.GetQueryable().AsQueryable()
                    join project in _projectTemplateRepository.GetQueryable().AsQueryable()
                        on task.ProjectTemplateId equals project.Id
                    where
                        !project.IsDeleted
                        && (
                            !string.IsNullOrEmpty(req.TaskName)
                                ? task.TaskName.Contains(req.TaskName.Trim())
                                : true
                        )
                        && (
                            !string.IsNullOrEmpty(req.Note)
                                ? task.Note.Contains(req.Note.Trim())
                                : true
                        )
                        && (
                            !string.IsNullOrEmpty(req.ProjectName)
                                ? project.ProjectName.Contains(req.ProjectName.Trim())
                                : true
                        )
                    orderby project.CreatedDate, task.CreatedDate descending

                    select new TaskTemplateDto
                    {
                        Id = task.Id,
                        FileId = task.FileId,
                        ProjectTemplateId = task.ProjectTemplateId,
                        ProjectName = project.ProjectName,
                        TaskName = task.TaskName,
                        Note = task.Note,
                        TotalDay = task.TotalDay,
                        TaskStatusType = task.TaskStatusType,
                        Priority = task.Priority,
                        TaskTemplateMemberIds = task.TaskTemplateMemberIds,
                    }
                );

                result.TotalItems = query.Count();

                if (req.Take > 0)
                {
                    result.Data = await query.Skip(req.Skip).Take(req.Take).ToListAsync();
                }
                else
                {
                    result.Data = await query.ToListAsync();
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(TaskTemplateRequest req)
        {
            ApiResponseBase<bool> result = new ApiResponseBase<bool>();
            try
            {
                if (req.Id.HasValue)
                {
                    var entity = await _taskTemplateRepository.FirstOrDefaultAsync(x =>
                        x.Id == req.Id.Value
                    );
                    if (entity != null)
                    {
                        req.CreatedDate = entity.CreatedDate;
                        entity = ObjectMapper.Map<TaskTemplateRequest, TaskTemplate>(req);
                        await _taskTemplateRepository.UpdateAsync(entity);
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
