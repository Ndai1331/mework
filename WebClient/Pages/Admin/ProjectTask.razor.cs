using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Blazorise;
using Contract.Comments;
using Contract.Files;
using Contract.Identity.UserManager;
using Contract.MissonTasks;
using Contract.Projects;
using Core.Enum;
using Core.Extension;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Components;
using WebClient.Exceptions;
using WebClient.Setting;
using Color = MudBlazor.Color;
using DateRange = BlazorDateRangePicker.DateRange;

namespace WebClient.Pages.Admin
{
    public partial class ProjectTask
    {
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public ProjectDto Project = new ProjectDto();
        public List<MissionTaskWithNavPropertiesDto> TasksDto = new List<MissionTaskWithNavPropertiesDto>();
        public CreateMissionTaskDto NewTask = new CreateMissionTaskDto();
        public UpdateProjectTaskViewModel EditingTask = new UpdateProjectTaskViewModel();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<string> EditingFileURls = new List<string>();
        public Guid EditingTaskId { get; set; }
        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public List<Guid> SelectedUserIds = new List<Guid>();
        public List<CommentWithNavPropertiesDto> CommentsDto = new List<CommentWithNavPropertiesDto>();
        public string HeaderTitle;

        public List<StatusPanel> StatusPanels { get; set; } = new List<StatusPanel>();

        [Parameter]
        [SupplyParameterFromQuery(Name = "projectId")]
        public Guid ProjectId { get; set; }
        
        [Parameter]
        [SupplyParameterFromQuery(Name = "taskId")]
        public Guid? TaskId { get; set; }
        public Modal CreateModal;
        public RZModel EditingModal;

        public IReadOnlyList<IBrowserFile?> NewFiles { get; set; }
        public IReadOnlyList<IBrowserFile?> EditFiles { get; set; }
        public string Content { get; set; }
        public bool IsVisible { get; set; }
        public TaskFilter Filter { get; set; } = new TaskFilter();
        [Inject] IMessageService _messageService { get; set; }


        public bool IsCreator = false;
        public bool IsCompleted = false;
        
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Project"];
                    Filter.ProjectId = ProjectId;
                    await GetUsers();
                    await CheckParticipant();
                    await InitTime();
                    StateHasChanged();
                },ActionType.LoadData);
            
            }
        }


        public async Task CheckParticipant()
        {
            
            var roles = await GetUserRolesAsync();
            if (!(roles.Contains("ADMIN")||roles.Contains("PROJECT")))
            {
                var userId = await GetUserIdAsync();
                if (!Users.Any(x => x.Id == userId))
                {
                    _navigationManager.NavigateTo("access");
           
                }
            }
            
            
       
           await GetTasks();
           await GetProject();
           if (TaskId.HasValue)
           {
               var item = TasksDto
                   .FirstOrDefault(x => x.MissionTask.Id == TaskId);
               if (item == null)
               {
                   NotifyMessage(NotificationSeverity.Warning,"Task không tìm thấy hoặc đã bị xóa trước đó",4000);
               }
               else
               {
                   ShowEditingModal(item);
               }
           }
           
        }
        
        public async Task InitTime()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);


            foreach (var item in Enum.GetValues(typeof(TaskStatusType)))
            {
                StatusPanels.Add(new StatusPanel()
                {
                    Status = (TaskStatusType) item,
                    IsCollapsed =  false
                });
            }
        }
        public async Task GetProject()
        {
            var res = await _projectService
                .GetAsync(ProjectId);

            Project = res != null ? res.Project : null;
        }
        public async Task GetTasks()
        {
            TasksDto = await _missionTaskService
                .GetListWithNavPropertiesAsync(Filter);
        }

        public async Task GetUsers()
        {
            Users = await _projectService.GetParticipants(ProjectId);
        }

        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
        }


        public Color SetColorByStatus(TaskStatusType taskStatus)
        {
            switch (taskStatus)
            {
                case TaskStatusType.Open:
                {
                    return Color.Tertiary;
                }
                case TaskStatusType.NeedReview:
                {
                    return Color.Secondary;
                }
                case TaskStatusType.Pending:
                {
                    return Color.Warning;
                }
                case TaskStatusType.InProcess:
                {
                    return Color.Primary;
                }

                case TaskStatusType.Rejected:
                {
                    return Color.Error;
                }

                case TaskStatusType.Completed:
                {
                    return Color.Success;
                }
                case TaskStatusType.Overdue:
                {
                    return Color.Dark;
                }
                
            }

            return Color.Warning;
        }


        public Color SetColorByPriority(PriorityType type)
        {
            switch (type)
            {
                case PriorityType.Urgent:
                {
                    return Color.Error;
                }
                case PriorityType.High:
                {
                    return Color.Secondary;
                }
                case PriorityType.Low:
                {
                    return Color.Default;
                }
                case PriorityType.Normal:
                {
                    return Color.Primary;
                }
            }

            return Color.Primary;
        }


        public async Task OnChangeSelectedStatus(object value)
        {
        }

        public async Task OnChangeSelectedPriority(object value)
        {
        }

        void Change(string text)
        {
            //
        }

        public async void ShowNewModal()
        {
            NewTask = new CreateMissionTaskDto();
            NewFiles = null;
            SelectedUserIds = new List<Guid>();
            NewTask.ProjectId = ProjectId;
            NewTask.CreatedBy = await GetUserIdAsync();
            await CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public async void ShowEditingModal(MissionTaskWithNavPropertiesDto item)
        {
            //async
            IsVisible = true;
            EditFiles = null;
            CheckIsEdited(item.MissionTask.TaskStatusType, item.MissionTask.CreatedBy);
            
            
            EditingTask = ObjectMapper.Map<MissionTaskDto, UpdateProjectTaskViewModel>(item.MissionTask);
            NewComment = new CreateUpdateCommentDto()
            {
                ContentType = CommentContentType.Note,
                CreatedBy = await GetUserIdAsync(),
                DestinationId = item.MissionTask.Id,
                CreationDate = DateTime.Now
            };
            EditingTask.DefinedUserIds = item.AssignedUsers.Select(x => x.Id).ToList();
            SelectedUserIds = EditingTask.DefinedUserIds;

            EditingTaskId = item.MissionTask.Id;
            EditingTask.ModifyBy = await GetUserIdAsync();
            
            //clone để xóa 
            EditingTask.Files = item.Files.CloneList();
            EditingTask.FileIds = EditingTask.Files
                .Select(x => x.Id).ToList();
            
            await  InvokeAsync( async () =>
            {
                CommentsDto = await _commentService
                    .GetListWithNavProperties(new CommentFilter() {DestinationId = EditingTaskId});
            }, ActionType.GetList); 
          
            IsVisible = false;
            await EditingModal.ShowModel();
            StateHasChanged();
        }

        public void HideEditModal()
        {
            EditingModal.HideModel();
        }

        public async Task CreateTask()
        {
            await InvokeAsync(async () =>
            {
                if (NewFiles is not null)
                {
                    var fileIds = await _uploadService
                        .UploadTaskFiles(NewFiles.ToList());
                    NewTask.FileIds = fileIds;
                }
                if (NewTask.StartDate > NewTask.EndDate)
                {
                    throw new FailedOperation("ngày bắt đầu không thể lớn hơn ngày kết thúc.vui lòng kiểm tra lại");
                }
                NewTask.DefinedUserIds = SelectedUserIds;
                await _missionTaskService
                    .CreateWithNavigationPropertiesAsync(NewTask);
                await GetTasks();
                HideNewModal();
            }, ActionType.Create, true);
        }

        public async Task UpdateTask()
        {
            await InvokeAsync(async () =>
            {
                if (EditFiles is not null)
                {
                    var fileIds = await _uploadService
                        .UploadTaskFiles(EditFiles.ToList());
                    EditingTask.FileIds.AddRange(fileIds);
                }
                if (EditingTask.StartDate > EditingTask.EndDate)
                {
                    throw new FailedOperation("ngày bắt đầu không thể lớn hơn ngày kết thúc.vui lòng kiểm tra lại");
                }
                var editTask = ObjectMapper.Map<UpdateProjectTaskViewModel, UpdateMissionTaskDto>(EditingTask);
                editTask.DefinedUserIds = SelectedUserIds;
                await _missionTaskService
                    .UpdateWithNavigationPropertiesAsync(editTask, EditingTaskId);
                HideEditModal();
                await GetTasks();
            }, ActionType.Update, true);
        }

        async Task OnChangeFileAtNewModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(async () =>
            {
                NewFiles = null;

                foreach (var item in e.GetMultipleFiles())
                {
                    if (item.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                        throw new FailedOperation("File size is too big. please choose file have less 10Mb");
                }

                NewFiles = e.GetMultipleFiles();
            }, ActionType.UploadFile);
        }


        async Task OnChangeFileAtEditingModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(async () =>
            {
                EditFiles = null;
                foreach (var item in e.GetMultipleFiles())
                {
                    if (item.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                        throw new FailedOperation("File size is too big. please choose file have less 10Mb");
                }

                EditFiles = e.GetMultipleFiles();
            }, ActionType.UploadFile);
        }

        List<MissionTaskWithNavPropertiesDto> GetTaskByStatus(TaskStatusType item)
        {
            return TasksDto
                .Where(x => x.MissionTask.TaskStatusType == item).ToList();
        }

        public bool AnyTaskByStatus(TaskStatusType item)
        {
            
            return TasksDto
                .Any(x => x.MissionTask.TaskStatusType == item);
        }
        


        async Task SendComment()
        {
            if (!NewComment.Content.IsNullOrWhiteSpace())
            {
                await InvokeAsync(async () =>
                {
                    var comment = await _commentService.CreateAsync(NewComment);
                    NewComment.Content = "";
                    CommentsDto.AddFirst(new CommentWithNavPropertiesDto()
                    {
                        User = new UserIdentityDto() {FullName = "You commented", Id = await GetUserIdAsync()},
                        Comment = comment
                    });
                }, ActionType.Create);
            }
        }

        public Color SetColorByFileExtension(string ext)
        {
            switch (ext)
            {
                case  ".pdf":
                {
                    return Color.Error;
                }

                case ".xlsx":
                {
                    return Color.Success;
                }
                case ".docx":
                {
                    return Color.Info;
                }
                default:
                {
                    return Color.Default;
                }
            }
        }

        public void DeleteEditingFile(Guid id)
        {
            EditingTask.FileIds.Remove(id);
            
            var item = EditingTask.Files
                .FirstOrDefault(x => x.Id == id);
            EditingTask.Files.Remove(item);
        }

        async Task DownloadFile(StaticFileDto item)
        {
            await JS.InvokeVoidAsync("downloadDifferentDomain", item.URL,item.Name);
        }
        
        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await InvokeAsync(async () =>
                {
                    var userId = await GetUserIdAsync();
                    if (!TasksDto.Any(x => x.MissionTask.CreatedBy == userId))
                    {
                        throw new UnauthorizedOperationException("Bạn không có quyền đề xóa công việc này");
                    }
                    
                    
                    await _missionTaskService.DeleteAsync(id);
                    await GetTasks();
                }, ActionType.Delete, true);
            }
        }
        
        void ClosedChip(Guid id)
        {
            SelectedUserIds.Remove(id);
        }
        
        
        async void CheckIsEdited(TaskStatusType type,Guid createdBy)
        {
            IsCompleted = false;
            IsCreator = false;

            IsCompleted = CheckCompletedTask(type);
            IsCreator = await CheckIsCreator(createdBy);
        }
        
        
        bool CheckCompletedTask(TaskStatusType type)
        {
            if (type == TaskStatusType.Completed)
            {
                return true;
            }

            return false;
        }
         
        public async Task<bool> CheckIsCreator(Guid creatorId)
        {
            if (creatorId == await GetUserIdAsync())
            {
                return true;
            }
            return false;
        }

        
    }

    public class StatusPanel
    {
        public TaskStatusType Status { get; set; } = TaskStatusType.Open;
        public ProjectStatusType ProjectStatus { get; set; } = ProjectStatusType.Completed;
        public bool IsCollapsed { get; set; }
    }

    public class UpdateProjectTaskViewModel
    {
        [Required] public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
        public TaskStatusType TaskStatusType { get; set; } = TaskStatusType.Pending;
        public PriorityType Priority { get; set; } = PriorityType.Normal;

        public Guid CreatedBy { get; set; }
        public Guid ModifyBy { get; set; }
        public Guid? ProjectId { get; set; }
        public List<Guid>? FileIds { get; set; } = new List<Guid>();
        public List<StaticFileDto> Files { get; set; } = new List<StaticFileDto>();
        public List<Guid>? DefinedUserIds { get; set; } = new List<Guid>();
    }
}