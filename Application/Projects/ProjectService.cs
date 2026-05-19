using System.Net;
using Application.Identity.UserManager;
using Application.PushNotificationServices;
using Contract.Identity.UserManager;
using Contract.MissonTasks;
using Contract.ProjectMembers;
using Contract.Projects;
using Contract.PushNotifications;
using Contract.TaskTemplates;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.Identity.Users;
using Domain.MissionTasks;
using Domain.Notifications;
using Domain.ProjectMembers;
using Domain.Projects;
using Domain.TaskFiles;
using Domain.UserTasks;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Helper;
using SqlServ4r.Repository.AppConfigs;
using SqlServ4r.Repository.Files;
using SqlServ4r.Repository.MissionTasks;
using SqlServ4r.Repository.NotificationHistories;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.ProjectMembers;
using SqlServ4r.Repository.Projects;
using SqlServ4r.Repository.ProjectTemplates;
using SqlServ4r.Repository.TaskFiles;
using SqlServ4r.Repository.TaskTemplates;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.UserTasks;
using Volo.Abp.DependencyInjection;

namespace Application.Projects
{
    public class ProjectService : ServiceBase, IProjectService, ITransientDependency
    {
        private readonly ProjectRepository _projectRepository;
        private readonly ProjectMemberRepository _projectMemberRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly UserRepository _userRepository;
        private readonly MissionTaskRepository _missionTaskRepository;
        private readonly UserTaskRepository _userTaskRepository;
        private readonly TaskFileRepository _taskFileRepository;
        private readonly AppConfigRepository _appConfigRepository;
        private readonly NotificationHistoryRepository _notificationHistoryRepository;
        private readonly UserManagerService _userManagerService;
        private readonly ProjectTemplateRepository _projectTemplateRepository;
        private readonly TaskTemplateRepository _taskTemplateRepository;
        private readonly StaticFileRepository _fileRepository;
        private readonly PushNotificationService _pushNotificationService;

        public ProjectService(
            TaskFileRepository taskFileRepository,
            ProjectRepository projectRepository,
            UserRepository userRepository,
            NotificationRepository notificationRepository,
            MissionTaskRepository missionTaskRepository,
            UserTaskRepository userTaskRepository,
            ProjectMemberRepository projectMember,
            UserManagerService userManagerService,
            NotificationHistoryRepository notificationHistoryRepository,
            AppConfigRepository appConfigRepository,
            ProjectTemplateRepository projectTemplateRepository,
            TaskTemplateRepository taskTemplateRepository,
            StaticFileRepository fileRepository,
            PushNotificationService pushNotificationService
        )
        {
            _taskFileRepository = taskFileRepository;
            _projectRepository = projectRepository;
            _projectMemberRepository = projectMember;
            _notificationRepository = notificationRepository;
            _missionTaskRepository = missionTaskRepository;
            _userRepository = userRepository;
            _userTaskRepository = userTaskRepository;
            _userManagerService = userManagerService;
            _notificationHistoryRepository = notificationHistoryRepository;
            _appConfigRepository = appConfigRepository;
            _projectTemplateRepository = projectTemplateRepository;
            _taskTemplateRepository = taskTemplateRepository;
            _fileRepository = fileRepository;
            _pushNotificationService = pushNotificationService;
        }

        public async Task<List<UserIdentityDto>> GetParticipants(Guid projectId)
        {
            var members = await _projectMemberRepository.GetListAsync(x =>
                x.ProjectId == projectId
            );
            var memberIds = members.Select(x => x.UserId);
            var users = await _userRepository.GetListAsync(x =>
                memberIds.Contains(x.Id) && !x.IsDelete && x.IsActive
            );
            return ObjectMapper.Map<List<User>, List<UserIdentityDto>>(users);
        }

        public async Task<ProjectWithStatisticsDto> GetAsync(Guid id)
        {
            var items = await GetListWithNavPropertiesAsync(new ProjectFilter() { Id = id });


            if (items is not null)
                return items.FirstOrDefault();
            else return null;
        }

        public async Task<ProjectDto> CloneAsync(CreateUpdateProjectDto input, Guid id)
        {
            var project = await _projectRepository
                .GetQueryable()
                .Where(x => !x.IsDeleted && x.Id == id)
                .Include(x => x.ProjectMembers)
                .FirstOrDefaultAsync();
            if (project == null)
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            var inputProject = ObjectMapper.Map<CreateUpdateProjectDto, Project>(input);
            var newProject = ObjectMapper.Map(inputProject, project);
            newProject.Id = Guid.NewGuid();

            var projectMembers = new List<ProjectMember>();
            foreach (var item in input.MemberIds)
            {
                projectMembers.Add(
                    new ProjectMember() { ProjectId = newProject.Id, UserId = item }
                );
            }

            var tasks = await _missionTaskRepository
                .GetQueryable()
                .Where(x => !x.IsDeleted && x.ProjectId == id)
                .Include(x => x.UserTasks)
                .ToListAsync();
            var userTasks = tasks.SelectMany(x => x.UserTasks).ToList();

            var newTasks = ObjectMapper.Map<List<MissionTask>, List<MissionTask>>(tasks);
            var newUserTasks = new List<UserTask>();

            foreach (var item in newTasks)
            {
                item.Id = Guid.NewGuid();
                item.ProjectId = newProject.Id;
                item.TaskStatusType = TaskStatusType.Pending;
                item.StartDate = DateTime.Now;
                item.EndDate = DateTime.Now.AddDays(1);
                item.Project = null;

                foreach (var userTask in item.UserTasks)
                {
                    newUserTasks.Add(new UserTask() { UserId = userTask.UserId, TaskId = item.Id });
                }

                item.UserTasks = null;
            }
            var excludedUserIds = newUserTasks.Select(x => x.UserId).Except(input.MemberIds);
            newUserTasks.RemoveAll(x => excludedUserIds.Contains(x.UserId));

            await _projectRepository.InsertAsync(newProject, false);
            await _projectMemberRepository.AddRangeAsync(projectMembers, false);
            await _missionTaskRepository.AddRangeAsync(newTasks, false);
            await _userTaskRepository.AddRangeAsync(newUserTasks, false);
            _projectRepository.Save();

            return null;
        }

        public async Task<ProjectDto> CreateAsync(CreateUpdateProjectDto input)
        {
            try
            {
                var project = ObjectMapper.Map<CreateUpdateProjectDto, Project>(input);
                await _projectRepository.InsertAsync(project);
                var result = ObjectMapper.Map<Project, ProjectDto>(project);


                //send notification new project
                await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                {
                    PushNotificationType = PushNotificationType.Firebase,
                    EntityId = result.Id,
                    Entity = EntityEnum.Project.ToString(),
                    Title = NotificationForApp.NotificationTitle["Project"],
                    Content = NotificationForApp.NotificationContent["ProjectAssign"].Replace("<<Id>>", project.Name.ToString()),
                    Users = input.MemberIds
                });
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
              
            
        }

        public async Task<ProjectDto> CreateWithAssignedUserAsync(CreateUpdateProjectDto input)
        {
            try
            {
                var project = await CreateAsync(input);
                var projectMembers = new List<ProjectMember>();
                input.MemberIds.Add(input.CreatedBy);
                var participants = input.MemberIds.Distinct();
                var notifications = new List<Notification>();

                if (participants.Count() > 0)
                {
                    foreach (var item in participants)
                    {
                        projectMembers.Add(
                            new ProjectMember() { UserId = item, ProjectId = project.Id }
                        );

                        notifications.Add(
                            new Notification()
                            {
                                ReceiverId = item,
                                DestinationCode = project.Id,
                                Type = NotificationType.Project,
                                Title = $"[Api.Project.Invite]:{input.Name}"
                            }
                        );
                    }

                    await _notificationRepository.AddRangeAsync(notifications);
                    await _projectMemberRepository.AddRangeAsync(projectMembers);
                }

                // create tasks
                if (input.ProjectTemplateId != null)
                {
                    var taskTemplates = await (
                        from task in _taskTemplateRepository.GetQueryable().AsQueryable()
                        join prj in _projectTemplateRepository.GetQueryable().AsQueryable()
                            on task.ProjectTemplateId equals prj.Id

                        join file in _fileRepository.GetQueryable().AsQueryable()
                            on task.FileId equals file.Id
                            into inFile
                        from file in inFile.DefaultIfEmpty()

                        where !prj.IsDeleted && task.ProjectTemplateId == input.ProjectTemplateId
                        orderby project.CreatedDate, task.CreatedDate descending

                        select new TaskTemplateDto
                        {
                            Id = task.Id,
                            FileId = task.FileId,
                            ProjectTemplateId = task.ProjectTemplateId,
                            ProjectName = prj.ProjectName,
                            TaskName = task.TaskName,
                            Note = task.Note,
                            TotalDay = task.TotalDay,
                            TaskStatusType = task.TaskStatusType,
                            Priority = task.Priority,
                            TaskTemplateMemberIds = task.TaskTemplateMemberIds,
                            FileName = file == null ? String.Empty : file.Name
                        }
                    ).ToListAsync();
                    List<MissionTask> tasks = new List<MissionTask>();
                    if (taskTemplates != null && taskTemplates.Count > 0)
                    {
                        foreach (var template in taskTemplates)
                        {
                            //create Tasks

                            var task = new MissionTask()
                            {
                                Name = template.TaskName,
                                Description = template.Note,
                                CreationTime = DateTime.Now,
                                StartDate = DateTime.Now,
                                EndDate = DateTime.Now.AddDays(template.TotalDay),
                                TaskStatusType = template.TaskStatusType,
                                Priority = template.Priority,
                                CreatedBy = project.CreatedBy,
                                ProjectId = project.Id,
                                IsDeleted = false
                            };
                            await _missionTaskRepository.AddAsync(task);

                            List<UserTask> newUserTasks = new List<UserTask>();
                            foreach (var userId in template.TaskTemplateMemberGuids)
                            {
                                newUserTasks.Add(
                                    new UserTask() { UserId = userId, TaskId = task.Id }
                                );
                            }

                            await _userTaskRepository.AddRangeAsync(newUserTasks);

                            if (template.FileId != null)
                            {
                                List<TaskFile> newTaskFile = new List<TaskFile>();

                                newTaskFile.Add(
                                    new TaskFile()
                                    {
                                        FileId = template.FileId.Value,
                                        TaskId = task.Id
                                    }
                                );

                                await _taskFileRepository.AddRangeAsync(newTaskFile);
                            }

                            //var listUserToken =
                            //    await _userManagerService.GetListUserTokenByFilterAsync(
                            //        new Contract.Firebases.PushNotificationDto
                            //        {
                            //            FilterUser =
                            //                new Contract.Identity.UserManager.UserFilterPagingModel
                            //                {
                            //                    UserIds = template.TaskTemplateMemberGuids
                            //                }
                            //        }
                            //    );

                            //await SendNotification.PushNotificationAsync(
                            //    listUserToken,
                            //    NotificationForApp.NotificationTitle["Task"],
                            //    NotificationForApp
                            //        .NotificationContent["TaskAssign"]
                            //        .Replace("<<Id>>", task.Name.ToString()),
                            //    _appConfigRepository,
                            //    _notificationHistoryRepository
                            //);


                            //send notification new task
                            await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                            {
                                PushNotificationType = PushNotificationType.Firebase,
                                EntityId = task.Id,
                                Entity = EntityEnum.MissionTask.ToString(),
                                Title = NotificationForApp.NotificationTitle["Task"],
                                Content = NotificationForApp.NotificationContent["TaskAssign"].Replace("<<Id>>", task.Name.ToString()),
                                Users = template.TaskTemplateMemberGuids
                            });
                        }
                    }
                }

                return project;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.Message);
                return null;
            }
        }

        public async Task<ProjectDto> UpdateAsync(CreateUpdateProjectDto input, Guid id)
        {
            var item = await _projectRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            var project = ObjectMapper.Map(input, item);
            _projectRepository.Update(project);

            //var listUserToken = await _userManagerService.GetListUserTokenByFilterAsync(
            //    new Contract.Firebases.PushNotificationDto
            //    {
            //        FilterUser = new Contract.Identity.UserManager.UserFilterPagingModel
            //        {
            //            UserIds = input.MemberIds
            //        }
            //    }
            //);

            //await SendNotification.PushNotificationAsync(
            //    listUserToken,
            //    NotificationForApp.NotificationTitle["Project"],
            //    NotificationForApp
            //        .NotificationContent["ProjectUpdate"]
            //        .Replace("<<Id>>", project.Name.ToString()),
            //    _appConfigRepository,
            //    _notificationHistoryRepository
            //);
            //send notification update project
            await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
            {
                PushNotificationType = PushNotificationType.Firebase,
                EntityId = project.Id,
                Entity = EntityEnum.Project.ToString(),
                Title = NotificationForApp.NotificationTitle["Project"],
                Content = NotificationForApp.NotificationContent["ProjectUpdate"].Replace("<<Id>>", project.Name.ToString()),
                Users = input.MemberIds
            });

            return ObjectMapper.Map<Project, ProjectDto>(project);
        }

        public async Task<ProjectDto> UpdateWithAssignedUserAsync(
            CreateUpdateProjectDto input,
            Guid id
        )
        {
            var projectDto = await UpdateAsync(input, id);

            var members = await _projectMemberRepository.GetListAsync(x => x.ProjectId == id);
            _projectMemberRepository.RemoveRange(members);
            var projectMembers = new List<ProjectMember>();
            var notifications = new List<Notification>();
            foreach (var item in input.MemberIds)
            {
                projectMembers.Add(new ProjectMember() { UserId = item, ProjectId = id });

                if (!members.Any(x => x.UserId == item))
                {
                    notifications.Add(
                        new Notification()
                        {
                            ReceiverId = item,
                            DestinationCode = id,
                            Type = NotificationType.Project,
                            Title = $"[Api.Project.Invite]:{input.Name}"
                        }
                    );
                }
            }

            await _notificationRepository.AddRangeAsync(notifications);
            await _projectMemberRepository.AddRangeAsync(projectMembers);

            //check





            return projectDto;
        }

        public async Task<bool> CheckParticipant(ParticipantCheckingRequestDto request)
        {
            var projectMembers = await _projectMemberRepository.GetListAsync(x =>
                x.ProjectId == request.ProjectId
            );

            foreach (var item in projectMembers)
            {
                Console.WriteLine(item.UserId);
            }
            var isParticipant = projectMembers.Any(x => x.UserId == request.UserId);
            return isParticipant;
        }

        public async Task DeleteAsync(Guid id)
        {
            var project = await _projectRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (project is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var tasks = await _missionTaskRepository.GetListAsync(x => x.ProjectId == project.Id);
            foreach (var task in tasks)
            {
                task.IsDeleted = true;
            }
            project.IsDeleted = true;

            _missionTaskRepository.UpdateRange(tasks);
            await _projectRepository.UpdateAsync(project);
        }

        public async Task<List<ProjectWithStatisticsDto>> GetListWithNavPropertiesAsync(
            ProjectFilter filter
        )
        {
            var projects = await _projectRepository.GetProjectStatistics(
                filter.Text,
                filter.Priority,
                filter.StatusType,
                filter.DepartmentId,
                filter.StartDay,
                filter.EndDay,
                filter.UserId,
                filter.Id
            );

            Dictionary<ProjectStatusType, int> enumOrder = new Dictionary<ProjectStatusType, int>()
            {
                { ProjectStatusType.InProcess, 1 },
                { ProjectStatusType.Pending, 2 },
                { ProjectStatusType.Rejected, 3 },
                { ProjectStatusType.Overdue, 4 },
                { ProjectStatusType.Completed, 5 },
            };
            projects = projects.OrderBy(x => enumOrder[x.Project.ProjectStatusType]).ToList();
            return ObjectMapper.Map<List<ProjectWithStatistics>, List<ProjectWithStatisticsDto>>(
                projects
            );
        }
    }
}
