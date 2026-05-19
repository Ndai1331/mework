using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contract.Departments;
using Contract.MissonTasks;
using Contract.Statistics;
using Core.Enum;
using Domain.Departments;
using Domain.Identity.Users;
using Domain.MissionTasks;
using Domain.Projects;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Projects
{
    public class ProjectRepository : GenericRepository<Project, Guid>, ITransientDependency
    {
        public ProjectRepository([NotNull] DreamContext context) : base(context)
        {
        }

        public async Task<List<Project>> GetProjects(Guid? userId)
        {
            var queryable = _context.Projects
                .Include(x => x.MissionTasks)
                .Where(x => !x.IsDeleted)
                 .WhereIf(userId.HasValue, x => x.ProjectMembers.Any(x => x.UserId == userId));

            return await queryable.ToListAsync();
        }
        public async Task<ProjectWithNavProperties> GetProjectWithNavProperties(Guid id)
        {
            var query = _context.Projects
                .Where(x => !x.IsDeleted)
                .Include(x => x.MissionTasks)
                .Select(x => new ProjectWithNavProperties()
                {
                    Project = x,
                    Member = x.ProjectMembers
                });

            return await query.FirstOrDefaultAsync() ?? new ProjectWithNavProperties();
        }

        public async Task<List<ProjectWithStatistics>> GetProjectStatistics(
            string? text = null,
            PriorityType? priorityType = null,
            ProjectStatusType? statusType = null,
            Guid? departmentId = null,
            DateTime? from = null,
            DateTime? to = null,
            Guid? userId = null,
            Guid? id = null
        )
        {

            var query = _context.Projects
                .Where(x => !x.IsDeleted)
                .WhereIf(!text.IsNullOrWhiteSpace(), x => x.Name.Contains(text))
                .WhereIf(from.HasValue && to.HasValue, x => x.CreationDate >= from && x.CreationDate <= to)
                .WhereIf(priorityType.HasValue, x => x.Priority == priorityType)
                .WhereIf(departmentId.HasValue, x => x.DepartmentId == departmentId)
                .WhereIf(userId.HasValue, x => x.ProjectMembers.Any(x => x.UserId == userId))
                .WhereIf(id.HasValue, x => x.Id == id.Value);

            if (statusType == ProjectStatusType.Overdue)
            {
                query = query.WhereIf(statusType.HasValue, x => x.ProjectStatusType != ProjectStatusType.Completed && x.ProjectStatusType != ProjectStatusType.Rejected && x.EndDate <= to);
            }
            else
            {
                query = query.WhereIf(statusType.HasValue, x => x.ProjectStatusType == statusType);
            }



            var executiveQuery = query.OrderBy(x => x.EndDate)
                  .Include(x => x.ProjectMembers)
                  .Include(x => x.MissionTasks)
                  .Include(x => x.Department)
                  .AsSplitQuery()
                  .Select(x => new ProjectWithStatistics()
                  {
                      Project = x,
                      CreatedBy = $"{x.User.FirstName} {x.User.LastName}",
                      CompletedTaskPercent = x.MissionTasks.Count(y => !y.IsDeleted) == 0
                          ? 100
                          : ((double)x.MissionTasks.Count(y => y.TaskStatusType == TaskStatusType.Completed && !y.IsDeleted) /
                             x.MissionTasks.Count(y => !y.IsDeleted)) * 100,
                      ProjectMember = x.ProjectMembers.Select(x => new UserIdentity()
                      { Id = x.UserId, FullName = $"{x.User.FirstName} {x.User.LastName}" }).ToList(),
                      DepartmentName = x.Department.Name
                  });



            return await executiveQuery.ToListAsync();
        }



        public async Task<WorkStatistics> WorkStatistics(
            Guid? userId = null,
            DateTime? from = null,
            DateTime? to = null)
        {
            var queryable = _context.Projects
                .Where(x => !x.IsDeleted)
                .WhereIf(from.HasValue && to.HasValue, x => x.CreationDate >= from && x.CreationDate <= to)
                .WhereIf(userId.HasValue, x => x.ProjectMembers.Any(x => x.UserId == userId));
            var projects = await queryable.ToListAsync();

            var queryable2 = _context.MissionTasks
                .Where(x => !x.IsDeleted)
                .WhereIf(from.HasValue && to.HasValue, x => x.CreationTime >= from && x.CreationTime <= to)
                .WhereIf(userId.HasValue, x => x.UserTasks.Any(x => x.UserId == userId));



            var tasks = await queryable2.ToListAsync();


        var result =  new WorkStatistics()
        {

                CompletedProjectCount = projects.Count(x => x.ProjectStatusType == ProjectStatusType.Completed),
                InProcessProjectCount = projects.Count(x => x.ProjectStatusType == ProjectStatusType.InProcess),
                CompletedTaskCount = tasks.Count(x => x.TaskStatusType == TaskStatusType.Completed),
                InProcessTaskCount = tasks.Count(x => x.TaskStatusType == TaskStatusType.InProcess),
                OverDueProjectCount = projects.Count(x => x.ProjectStatusType != ProjectStatusType.Completed && x.ProjectStatusType != ProjectStatusType.Rejected && x.EndDate <= to),
                OverDueTaskCount = tasks.Count(x => x.TaskStatusType != TaskStatusType.Completed && x.TaskStatusType != TaskStatusType.Rejected && x.EndDate <= to),
                DetailTaskStatistics = tasks.GroupBy(x => x.CreationTime.Date)
                .Select(x => new DetailTaskStatistics()
                {
                    Date = x.Key,
                    InProcessTaskCount = x.Count(y => y.TaskStatusType == TaskStatusType.InProcess),
                    CompletedTaskCount = x.Count(y => y.TaskStatusType == TaskStatusType.Completed),
                    OverDueTaskCount = x.Count(y => y.TaskStatusType != TaskStatusType.Completed && y.TaskStatusType != TaskStatusType.Rejected && y.EndDate <= to),
                    HighPriorityTaskCount = x.Count(y => y.Priority == PriorityType.High),
                    NormalPriorityTaskCount = x.Count(y => y.Priority == PriorityType.Normal),
                    UrgentPriorityTaskCount = x.Count(y => y.Priority == PriorityType.Urgent),
                    LowPriorityTaskCount = x.Count(y => y.Priority == PriorityType.Low)
                }).ToList()
            };

            return result;
        }

        public async Task<List<DepartmentTaskDto>> GetTaskDepartmentStatistics(
            Guid? departmentId
            , DateTime? from = null,
            DateTime? to = null)
        {

            var departments = await _context.Departments.ToListAsync();
            var filterDepartments = new List<Department>();
            var results = new List<DepartmentTaskDto>();

            if (departmentId == null)
            {
                var root = departments.FirstOrDefault(x => x.ODX == 0);
                if (root == null) return results;
                filterDepartments = departments.Where(x => x.ParentCode == root.Id).ToList();
            }
            else
            {
                filterDepartments = departments.Where(x => x.ParentCode == departmentId).ToList();
            }

            var projects = _context.Projects.Where(p => !p.IsDeleted && p.DepartmentId.HasValue)
                .Select(x => new { DepartmentId = x.DepartmentId, Tasks = x.MissionTasks }).ToList();

            foreach (var item in filterDepartments)
            {
                var childIds = GetChildDepartmentIdAsync(item.Id, departments);
                var filterProjects = projects
                    .Where(x => childIds.Contains(x.DepartmentId.Value) || x.DepartmentId == item.Id);
                results.Add(new DepartmentTaskDto()
                {
                    Department = new BasicDepartmentInfoDto
                    {
                        Id = item.Id,
                        Name = item.Name
                    },
                    TaskInfos = filterProjects.SelectMany(x => x.Tasks.Where(t => !t.IsDeleted && t.CreationTime >= from && t.CreationTime <= to)).Select(x => new BasicTaskInfoDto()
                    {
                        Id = x.Id,
                        Priority = x.Priority,
                        TaskStatusType = x.TaskStatusType,
                        EndDate = x.EndDate
                    }).ToList()
                });
            }


            return results;
        }




        private List<Guid> GetChildDepartmentIdAsync(Guid parentID, List<Department> departments)
        {
            var childIds = new List<Guid>();
            childIds = HandleRecursiveChildDepartmentId(parentID, childIds, departments);
            return childIds;
        }




        private List<Guid> HandleRecursiveChildDepartmentId(Guid parentId, List<Guid> ChildFolderIds, List<Department> departments)
        {
            var childIds = departments.Where(x => x.ParentCode == parentId)
                .Select(x => x.Id);
            ChildFolderIds.AddRange(childIds);
            foreach (var item in childIds)
            {
                HandleRecursiveChildDepartmentId(item, ChildFolderIds, departments);
            }

            return ChildFolderIds;
        }



    }
}