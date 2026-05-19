using Core.Enum;
using Domain.Identity.Users;
using Domain.MissionTasks;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.MissionTasks
{
    public class MissionTaskRepository : GenericRepository<MissionTask, Guid>, ITransientDependency
    {
        public MissionTaskRepository([NotNull] DreamContext context) : base(context)
        {
        }

        public async Task<List<MissionTaskWithNavProperties>> GetListWithNavProperties(Guid? projectId = null,
            DateTime? from = null,
            DateTime? to = null,
            Guid? userId = null,
            PriorityType? priorityType = null,
            TaskStatusType? statusType = null)
        {
            var query = _context.MissionTasks
                .Where(x => !x.IsDeleted)
                .WhereIf(from.HasValue && to.HasValue, x => x.CreationTime >= from && x.CreationTime <= to)
                .WhereIf(projectId.HasValue, x => x.ProjectId == projectId)
                .WhereIf(priorityType.HasValue, x => x.Priority == priorityType)
                .WhereIf(userId.HasValue, x => x.UserTasks.Any(x => x.UserId == userId));


            if (statusType == TaskStatusType.Overdue)
            {
                query = query.WhereIf(statusType.HasValue, x => x.TaskStatusType != TaskStatusType.Completed && x.TaskStatusType != TaskStatusType.Rejected &&
                                                                x.EndDate <= to);
            }
            else
            {
                query = query.WhereIf(statusType.HasValue, x => x.TaskStatusType == statusType);
            }


            var executiveQuery = query.OrderByDescending(x => x.EndDate)
                .Include(x => x.UserTasks).ThenInclude(x => x.User)
                .Include(x => x.TaskFiles)
                .AsSplitQuery()
                .OrderBy(x => x.EndDate)
                .Select(x => new MissionTaskWithNavProperties()
                {
                    ProjectName = x.Project.Name,
                    MissionTask = x,
                    CreatedNameBy = $"{x.User.FirstName} {x.User.LastName}",
                    Files = _context.StaticFiles.Where(f => x.TaskFiles
                        .Select(x => x.FileId).Contains(f.Id)).ToList(),
                    AssignedUsers = x.UserTasks
                        .Select(x => new UserIdentity() { Id = x.UserId, FullName = $"{x.User.FirstName}{x.User.LastName}" }).ToList()
                });

            return await executiveQuery.ToListAsync();
        }

        public async Task<MissionTaskWithNavProperties> GetWithNavProperties(Guid id)
        {
            var query = _context.MissionTasks
                .Where(x => !x.IsDeleted && x.Id == id)
                .Include(x => x.TaskFiles)
                .Include(x => x.UserTasks)
                .ThenInclude(x => x.User)
                .Select(x => new MissionTaskWithNavProperties()
                {
                    MissionTask = x,
                    CreatedNameBy = $"{x.User.FirstName}{x.User.LastName}",
                    Files = _context.StaticFiles.Where(f => x.TaskFiles
                        .Select(x => x.FileId).Contains(f.Id)).ToList(),
                    AssignedUsers = x.UserTasks
                        .Select(x => new UserIdentity() { Id = x.UserId, FullName = $"{x.User.FirstName}{x.User.LastName}" }).ToList()
                });

            return await query.FirstOrDefaultAsync() ?? new MissionTaskWithNavProperties();
        }

    }
}