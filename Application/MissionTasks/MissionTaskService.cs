using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Application.Identity.UserManager;
using Application.PushNotificationServices;
using AutoMapper.Internal.Mappers;
using Contract.MissonTasks;
using Contract.Projects;
using Contract.PushNotifications;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Core.Extension;
using Domain.Comments;
using Domain.MissionTasks;
using Domain.Notifications;
using Domain.Projects;
using Domain.StaticFiles;
using Domain.TaskFiles;
using Domain.UserTasks;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Helper;
using SqlServ4r.Repository.AppConfigs;
using SqlServ4r.Repository.Comments;
using SqlServ4r.Repository.FileDocuments;
using SqlServ4r.Repository.Files;
using SqlServ4r.Repository.MissionTasks;
using SqlServ4r.Repository.NotificationHistories;
using SqlServ4r.Repository.Notifications;
using SqlServ4r.Repository.Projects;
using SqlServ4r.Repository.TaskFiles;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.UserTasks;
using Volo.Abp.DependencyInjection;

namespace Application.MissionTasks
{
    public class MissionTaskService : ServiceBase, IMissionTaskService, ITransientDependency
    {
        private readonly MissionTaskRepository _missionTaskRepository;
        private readonly UserRepository _userRepository;
        private readonly UserTaskRepository _userTaskRepository;
        private readonly CommentRepository _commentRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly ProjectRepository _projectRepository;
        private readonly TaskFileRepository _taskFileRepository;
        private readonly AppConfigRepository _appConfigRepository;
        private readonly NotificationHistoryRepository _notificationHistoryRepository;
        private readonly UserManagerService _userManagerService;
        private readonly PushNotificationService _pushNotificationService;
        private readonly DocumentFileRepository _documentFileRepository;
        private readonly StaticFileRepository _staticFileRepository;
        public MissionTaskService(MissionTaskRepository missionTaskRepository, UserRepository userRepository,
            UserTaskRepository userTaskRepository,
            TaskFileRepository taskFileRepository,
            NotificationRepository notificationRepository,
            ProjectRepository projectRepository,
            CommentRepository commentRepository,
            UserManagerService userManagerService,
            NotificationHistoryRepository notificationHistoryRepository,
           AppConfigRepository appConfigRepository,
            PushNotificationService pushNotificationService,
            DocumentFileRepository documentFileRepository,
            StaticFileRepository staticFileRepository)
        {
            _missionTaskRepository = missionTaskRepository;
            _userRepository = userRepository;
            _userTaskRepository = userTaskRepository;
            _commentRepository = commentRepository;
            _taskFileRepository = taskFileRepository;
            _projectRepository = projectRepository;
            _notificationRepository = notificationRepository;
            _userManagerService = userManagerService;
            _notificationHistoryRepository = notificationHistoryRepository;
            _appConfigRepository = appConfigRepository;
            _pushNotificationService = pushNotificationService;
            _documentFileRepository = documentFileRepository;
            _staticFileRepository = staticFileRepository;
        }


        public async Task<MissionTaskWithNavPropertiesDto> GetWithNavPropertiesAsync(Guid id)
        {
            var item = await _missionTaskRepository.GetWithNavProperties(id);
            return ObjectMapper.Map<MissionTaskWithNavProperties, MissionTaskWithNavPropertiesDto>(item);
        }

        public async Task<List<BasicInfoProjectDto>> LookUpProjects(TaskProjectFilter filter)
        {

            var projects = await _projectRepository.GetProjects(filter.UserId);

            var basicInfoProjects = projects
            .Where(x => (x.ProjectStatusType != ProjectStatusType.Completed
                                              && x.ProjectStatusType != ProjectStatusType.Rejected)

                                              &&
                                              (x.MissionTasks.Count(y => !y.IsDeleted) == 0
                                   ? 100
                                   : ((double)x.MissionTasks.Count(y => y.TaskStatusType == TaskStatusType.Completed && !y.IsDeleted) /
                                      x.MissionTasks.Count(y => !y.IsDeleted)) * 100) < 100
                                              )



                .Select(x =>
                new BasicInfoProjectDto()
                {
                    Id = x.Id,
                    Name = x.Name,
                    ProjectStatusType = x.ProjectStatusType
                }).ToList();


            return basicInfoProjects;
        }

        public async Task<MissionTaskDto> CreateAsync(CreateMissionTaskDto input)
        {
            var missionTask = ObjectMapper.Map<CreateMissionTaskDto, MissionTask>(input);
            await _missionTaskRepository.InsertAsync(missionTask);

            //send notification new task
            //var listUserToken = await _userManagerService.GetListUserTokenByFilterAsync(new Contract.Firebases.PushNotificationDto 
            //{ 
            //    FilterUser = new Contract.Identity.UserManager.UserFilterPagingModel{ UserIds = input.DefinedUserIds }
            //});

            //await SendNotification.PushNotificationAsync(listUserToken, 
            //    NotificationForApp.NotificationTitle["Task"], 
            //    NotificationForApp.NotificationContent["TaskAssign"].Replace("<<Id>>", missionTask.Name.ToString()), 
            //    _appConfigRepository, _notificationHistoryRepository);

            await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
            {
                PushNotificationType = PushNotificationType.Firebase,
                EntityId = missionTask.Id,
                Entity = EntityEnum.MissionTask.ToString(),
                Title = NotificationForApp.NotificationTitle["Task"],
                Content = NotificationForApp.NotificationContent["TaskAssign"].Replace("<<Id>>", missionTask.Name.ToString()),
                Users = input.DefinedUserIds
            });



            return ObjectMapper.Map<MissionTask, MissionTaskDto>(missionTask);
        }



        public async Task<MissionTaskDto> CreateWithNavigationPropertiesAsync(CreateMissionTaskDto input)
        {
            try
            {
                var missionTask = await CreateAsync(input);
                var missionTaskMembers = new List<UserTask>();
                var notifications = new List<Notification>();


                foreach (var item in input.DefinedUserIds)
                {
                    missionTaskMembers.Add(new UserTask()
                    {
                        UserId = item,
                        TaskId = missionTask.Id
                    });

                    notifications.Add(new Notification()
                    {
                        ReceiverId = item,
                        DestinationCode = missionTask.Id,
                        Type = NotificationType.Task,
                        Title = $"[Api.MissionTask.Assignment]:{input.Name}"
                    });

                }

                var taskFiles = new List<TaskFile>();
                foreach (var item in input.FileIds)
                {

                    var staticFileExist = await _staticFileRepository.AnyAsync(x => x.Id == item);
                    if (!staticFileExist)
                    {
                        var documentFile = await _documentFileRepository.FirstOrDefaultAsync(x => x.Id == item);
                        if (documentFile is not null)
                        {
                            await _staticFileRepository.AddAsync(new StaticFile()
                            {
                                Id = item,
                                Name = documentFile.Name,
                                Extension = documentFile.Extentions,
                                URL = documentFile.URL,
                                Path = documentFile.AbsolutePath
                            });

                            taskFiles.Add(new TaskFile()
                            {
                                FileId = item,
                                TaskId = missionTask.Id
                            });

                        }
                    }
                    else
                    {
                        taskFiles.Add(new TaskFile()
                        {
                            FileId = item,
                            TaskId = missionTask.Id
                        });
                    }
                }

                await _taskFileRepository
                          .AddRangeAsync(taskFiles);

                await _userTaskRepository.AddRangeAsync(missionTaskMembers);
                await _notificationRepository.AddRangeAsync(notifications);

                return missionTask;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }

        public async Task<MissionTaskDto> UpdateAsync(UpdateMissionTaskDto input, Guid id)
        {
            var item = await _missionTaskRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            var missionTask = ObjectMapper.Map(input, item);
            _missionTaskRepository.Update(missionTask);


            //send notification new task
            await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
            {
                PushNotificationType = PushNotificationType.Firebase,
                EntityId = id,
                Entity = EntityEnum.MissionTask.ToString(),
                Title = NotificationForApp.NotificationTitle["Task"],
                Content = NotificationForApp.NotificationContent["TaskUpdate"].Replace("<<Id>>", missionTask.Name.ToString()),
                Users = input.DefinedUserIds
            });

            return ObjectMapper.Map<MissionTask, MissionTaskDto>(missionTask);
        }



        public async Task<MissionTaskDto> UpdateWithNavigationPropertiesAsync(UpdateMissionTaskDto input, Guid id)
        {

            var currentTask = await _missionTaskRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (currentTask is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var oldTask = ObjectMapper.Map<MissionTask, MissionTask>(currentTask);
            var newTask = ObjectMapper.Map(input, currentTask);
            _missionTaskRepository.Update(newTask);
            var editor = await _userRepository
                .FirstOrDefaultAsync(x => x.Id == input.ModifyBy);
            if (editor is null) throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            var systemComment = $"<b>{editor.FirstName + " " + editor.LastName}</b>: [Api.TaskComment.SystemComment]";
            if (oldTask.Description != newTask.Description) systemComment += " " + $"[Description] [From]: {oldTask.Description}.";
            if (oldTask.Priority != newTask.Priority) systemComment += " " + $"[Priority]:<b>[Enum:PriorityType:{(int)oldTask.Priority}]</b> [to] <b>[Enum:PriorityType:{(int)newTask.Priority}]</b>.";
            if (oldTask.TaskStatusType != newTask.TaskStatusType) systemComment += " " + $"[Status]: <b>[Enum:TaskStatusType:{(int)oldTask.TaskStatusType}]</b> [to] <b>[Enum:TaskStatusType:{(int)newTask.TaskStatusType}]</b>.";
            systemComment += " " + $"[AtDay] {DateTime.Now.ToDate()}";

            // kiểm tra member
            var notifications = new List<Notification>();
            var currentMembers = await _userTaskRepository
                .GetListAsync(x => x.TaskId == id);
            _userTaskRepository.RemoveRange(currentMembers);
            var newMembers = new List<UserTask>();
            foreach (var item in input.DefinedUserIds)
            {
                newMembers.Add(new UserTask()
                {
                    UserId = item,
                    TaskId = id
                });


                if (!currentMembers.Any(x => x.UserId == item))
                {
                    notifications.Add(new Notification()
                    {
                        ReceiverId = item,
                        DestinationCode = id,
                        Type = NotificationType.Task,
                        Title = $"[Api.MissionTask.Assignment]:{input.Name}"
                    });
                }
            }


            await _userTaskRepository.AddRangeAsync(newMembers);


            var files = await _taskFileRepository
                .GetListAsync(x => x.TaskId == id);
            _taskFileRepository.RemoveRange(files);

            var taskFiles = new List<TaskFile>();
            foreach (var item in input.FileIds)
            {
                taskFiles.Add(new TaskFile()
                {
                    FileId = item,
                    TaskId = id
                });
            }
            await _taskFileRepository
                .AddRangeAsync(taskFiles);













            await _commentRepository.AddAsync(new Comment()
            {
                Content = systemComment,
                ContentType = CommentContentType.System,
                DestinationId = id,
                CreatedBy = input.CreatedBy
            });
            await _notificationRepository.AddRangeAsync(notifications);



            return ObjectMapper.Map<MissionTask, MissionTaskDto>(newTask);
        }


        public async Task<MissionTaskDto> UpdateRequestForAssignedUser(TaskUpdateRequestDto input)
        {
            var item = await _missionTaskRepository.FirstOrDefaultAsync(x => x.Id == input.Id);
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            item.Description = input.Description;
            item.TaskStatusType = input.TaskStatusType;
            await _missionTaskRepository.UpdateAsync(item);

            return ObjectMapper.Map<MissionTask, MissionTaskDto>(item);
        }


        public async Task DeleteAsync(Guid id)
        {
            var item = await _missionTaskRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            item.IsDeleted = true;
            await _missionTaskRepository.UpdateAsync(item);
        }

        public async Task<MissionTaskDto> GetAsync(Guid id)
        {
            var item = await _missionTaskRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            return ObjectMapper.Map<MissionTask, MissionTaskDto>(item);
        }


        public async Task<List<MissionTaskWithNavPropertiesDto>> GetListWithNavPropertiesAsync(TaskFilter input)
        {
            var missionTasks = await _missionTaskRepository
                .GetListWithNavProperties(projectId: input.ProjectId,
                    from: input.StartDay,
                    to: input.EndDay,
                    priorityType: input.Priority,
                    statusType: input.StatusType,
                    userId: input.UserId);
            return ObjectMapper.Map<List<MissionTaskWithNavProperties>, List<MissionTaskWithNavPropertiesDto>>(missionTasks);
        }
    }
}