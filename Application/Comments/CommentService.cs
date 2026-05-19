using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Application.MissionTasks;
using Application.PushNotificationServices;
using Contract.Comments;
using Contract.MissonTasks;
using Contract.PushNotifications;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.Comments;
using Domain.MissionTasks;
using SqlServ4r.Repository.Comments;
using SqlServ4r.Repository.Users;
using SqlServ4r.Repository.UserTasks;
using Volo.Abp.DependencyInjection;
using static iTextSharp.text.pdf.AcroFields;

namespace Application.Comments
{
    public class CommentService : ServiceBase,ICommentService,ITransientDependency
    {
        private readonly CommentRepository _commentRepository;
        private readonly UserRepository _userRepository;
        private readonly PushNotificationService _pushNotificationService;
        private readonly UserTaskRepository _userTaskRepository;


        public CommentService(CommentRepository commentRepository,
            UserRepository userRepository,
            PushNotificationService pushNotificationService,
            UserTaskRepository userTaskRepository)
        {
            _commentRepository = commentRepository;
            _userRepository = userRepository;
            _userTaskRepository = userTaskRepository;
            _pushNotificationService = pushNotificationService;
        }


        public async Task<CommentDto> CreateAsync(CreateUpdateCommentDto input)
        {
            var comment = ObjectMapper.Map<CreateUpdateCommentDto, Comment>(input);
            await _commentRepository.AddAsync(comment);

            //push noti if commentType = task
            if(input.CommentType == Core.Enum.CommentType.Task)
            {
                var userTasks = await _userTaskRepository.GetListAsync(x=>x.TaskId == input.DestinationId);
                if(userTasks != null && userTasks.Count > 0)
                {
                    await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                    {
                        PushNotificationType = PushNotificationType.Firebase,
                        EntityId = comment.Id,
                        Entity = EntityEnum.Comment.ToString(),
                        Title = NotificationForApp.NotificationTitle["Comment"],
                        Content = NotificationForApp.NotificationContent["Comment"],
                        Users = userTasks.Select(x => x.UserId).ToList()
                    });
                }
            }
            return ObjectMapper.Map<Comment,CommentDto>(comment);
        }

        public async Task<CommentDto> UpdateAsync(CreateUpdateCommentDto input, Guid id)
        {

            var item = await _commentRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            var comment = ObjectMapper.Map(input,item);
             await _commentRepository.UpdateAsync(comment);
            //push noti if commentType = task
            if (input.CommentType == Core.Enum.CommentType.Task)
            {
                var userTasks = await _userTaskRepository.GetListAsync(x => x.TaskId == input.DestinationId);
                if (userTasks != null && userTasks.Count > 0)
                {
                    await _pushNotificationService.CreateAsync(new TablePushNotificationDto()
                    {
                        PushNotificationType = PushNotificationType.Firebase,
                        EntityId = comment.Id,
                        Entity = EntityEnum.Comment.ToString(),
                        Title = NotificationForApp.NotificationTitle["Comment"],
                        Content = NotificationForApp.NotificationContent["CommentUpdate"],
                        Users = userTasks.Select(x => x.UserId).ToList()
                    });
                }
            }
            return ObjectMapper.Map<Comment,CommentDto>(comment);
        }

        public async Task<List<CommentWithNavPropertiesDto>> GetListByDestinationId(Guid Id)
        {
            var comments = await _commentRepository.GetListWithNavProperties(Id);
            return ObjectMapper.Map<List<CommentWithNavProperties>, List<CommentWithNavPropertiesDto>>(comments);
        }


        public async Task DeleteAsync(Guid id)
        {
            var item = await _commentRepository.FirstOrDefaultAsync(x => x.Id == id);
            
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _commentRepository.Remove(item);
        }

        public async Task<List<CommentDto>> GetListAsync()
        {
            var comments = await _commentRepository.ToListAsync();
            return ObjectMapper.Map<List<Comment>, List<CommentDto>>(comments);
        }

        public async Task<List<CommentWithNavPropertiesDto>> GetListWithNavProperties(CommentFilter filter)
        {
            var comments = await _commentRepository.GetListWithNavProperties(filter.DestinationId);
            return ObjectMapper.Map<List<CommentWithNavProperties>, List<CommentWithNavPropertiesDto>>(comments);
        }
    }
}