using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper.Internal.Mappers;
using BlazorDateRangePicker;
using Blazorise;
using Contract.Comments;
using Contract.Files;
using Contract.Identity.UserManager;
using Contract.MissonTasks;
using Contract.Projects;
using Core.Enum;
using Core.Extension;
using Domain.Projects;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;
using WebClient.Components;
using WebClient.Exceptions;
using WebClient.Helper;
using WebClient.Service.JS;
using WebClient.Setting;
using static MudBlazor.CategoryTypes;
using Color = MudBlazor.Color;


namespace WebClient.Pages.Admin
{
    public partial class MyTask
    {
        public Dictionary<string, DateRange> DateRanges { get; set; } =
            new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public ProjectDto Project = new ProjectDto();
        public List<BasicInfoProjectDto> MyProjects = new List<BasicInfoProjectDto>();
        public List<MissionTaskWithNavPropertiesDto> TasksDto =
            new List<MissionTaskWithNavPropertiesDto>();
        public CreateMissionTaskDto NewTask = new CreateMissionTaskDto();
        public UpdateProjectTaskViewModel EditingTask = new UpdateProjectTaskViewModel();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<string> EditingFileURls = new List<string>();
        public Guid EditingTaskId { get; set; }
        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public List<Guid> SelectedUserIds = new List<Guid>();
        public List<CommentWithNavPropertiesDto> CommentsDto =
            new List<CommentWithNavPropertiesDto>();
        public string HeaderTitle;

        public List<StatusPanel> StatusPanels { get; set; } = new List<StatusPanel>();

        public Modal CreateModal;
        public RZModel EditingModal;

        public IReadOnlyList<IBrowserFile?> NewFiles { get; set; }
        public IReadOnlyList<IBrowserFile?> EditFiles { get; set; }
        public string Content { get; set; }
        public bool IsVisible { get; set; }

        [Inject]
        IMessageService _messageService { get; set; }
        public TaskFilter Filter { get; set; } = new TaskFilter();

        [Parameter]
        [SupplyParameterFromQuery(Name = "status")]
        public string? Status { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "startDay")]
        public DateTime? StarDay { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "endDay")]
        public DateTime? EndDay { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "attachedFileId")]
        public Guid? AttachedFileId { get; set; }

        public bool IsCreator { get; set; } = false;
        public bool IsCompleted = false;

        protected override async Task OnInitializedAsync()
        {
            await InvokeAsync(
                async () =>
                {
                    await InitTime();
                    await CheckHasValueQuery();
                    await GetMyProjects();
                    Filter.UserId = await GetUserIdAsync();
                    await GetTasks();
                },
                ActionType.LoadData
            );
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(
                    async () =>
                    {
                        HeaderTitle = L["Project"];
                        //await InitTime();
                        //await CheckHasValueQuery();
                        //await GetMyProjects();
                        //Filter.UserId = await GetUserIdAsync();
                        //await GetTasks();
                        StateHasChanged();
                    },
                    ActionType.LoadData
                );
            }
        }

        public async Task CheckHasValueQuery()
        {
            if (!Status.IsNullOrWhiteSpace())
            {
                Filter.StatusType = (TaskStatusType)Enum.Parse(typeof(TaskStatusType), Status);
            }

            if (StarDay.HasValue && EndDay.HasValue)
            {
                Filter.StartDay = StarDay;
                Filter.EndDay = EndDay;
            }

            if (AttachedFileId.HasValue)
            {
                await GetMyProjects();
                ShowNewModal();
                NewTask.FileIds.Add(AttachedFileId.Value);
            }
        }

        public async Task GetMyProjects()
        {
            MyProjects = await _missionTaskService.LookUpProjects(
                new TaskProjectFilter() { UserId = await GetUserIdAsync() }
            );
        }

        public async Task InitTime()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) =
                await GetDateRangePickersWithDefault();
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );

            foreach (var item in Enum.GetValues(typeof(TaskStatusType)))
            {
                StatusPanels.Add(
                    new StatusPanel() { Status = (TaskStatusType)item, IsCollapsed = false }
                );
            }
        }

        public async Task GetTasks()
        {
            TasksDto = await _missionTaskService.GetListWithNavPropertiesAsync(Filter);
        }

        public async Task GetUsers(Guid projectId)
        {
            Users = await _projectService.GetParticipants(projectId);
        }

        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
            await GetTasks();
        }

        public async Task OnChangeSelectedProject()
        {
            await GetUsers(NewTask.ProjectId);
        }

        public string IsOverDue(MissionTaskDto item)
        {
            if (
                item.EndDate <= DateTime.Now
                && item.TaskStatusType != TaskStatusType.Completed
                && item.TaskStatusType != TaskStatusType.Rejected
            )
            {
                return "overdue-box-border project-task-list-item";
            }

            return "project-task-list-item";
        }

        public Color SetColorByProjectStatus(ProjectStatusType status)
        {
            switch (status)
            {
                case ProjectStatusType.Pending:
                    {
                        return Color.Warning;
                    }
                case ProjectStatusType.InProcess:
                    {
                        return Color.Primary;
                    }
                    return Color.Warning;
            }

            return Color.Warning;
        }

        public Color SetColorByTaskStatus(TaskStatusType taskStatus)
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
            await GetTasks();
        }

        public async Task OnChangeSelectedPriority(object value)
        {
            await GetTasks();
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
            NewTask.CreatedBy = await GetUserIdAsync();
            await CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }

        async void CheckIsEdited(TaskStatusType type, Guid createdBy)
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

        public async void ShowEditingModal(MissionTaskWithNavPropertiesDto item)
        {
            //async
            IsVisible = true;
            IsCreator = false;
            EditFiles = null;
            CheckIsEdited(item.MissionTask.TaskStatusType, item.MissionTask.CreatedBy);
            await GetUsers(item.MissionTask.ProjectId.Value);
            EditingTask = ObjectMapper.Map<MissionTaskDto, UpdateProjectTaskViewModel>(
                item.MissionTask
            );
            IsCreator = await CheckIsCreator(EditingTask.CreatedBy);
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
            EditingTask.FileIds = EditingTask.Files.Select(x => x.Id).ToList();
            await InvokeAsync(
                async () =>
                {
                    CommentsDto = await _commentService.GetListWithNavProperties(
                        new CommentFilter() { DestinationId = EditingTaskId }
                    );
                },
                ActionType.GetList
            );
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
            await InvokeAsync(
                async () =>
                {
                    if (NewFiles is not null)
                    {
                        var fileIds = await _uploadService.UploadTaskFiles(NewFiles.ToList());
                        NewTask.FileIds = fileIds;
                    }
                    if (NewTask.StartDate > NewTask.EndDate)
                    {
                        throw new FailedOperation(
                            "ngày bắt đầu không thể lớn hơn ngày kết thúc.vui lòng kiểm tra lại"
                        );
                    }
                    NewTask.DefinedUserIds = SelectedUserIds;
                    await _missionTaskService.CreateWithNavigationPropertiesAsync(NewTask);
                    await GetTasks();
                    HideNewModal();
                },
                ActionType.Create,
                true
            );
        }

        public async Task UpdateTask()
        {
            await InvokeAsync(
                async () =>
                {
                    if (EditFiles is not null)
                    {
                        var fileIds = await _uploadService.UploadTaskFiles(EditFiles.ToList());
                        EditingTask.FileIds.AddRange(fileIds);
                    }
                    if (EditingTask.StartDate > EditingTask.EndDate)
                    {
                        throw new FailedOperation(
                            "ngày bắt đầu không thể lớn hơn ngày kết thúc.vui lòng kiểm tra lại"
                        );
                    }
                    var editTask = ObjectMapper.Map<
                        UpdateProjectTaskViewModel,
                        UpdateMissionTaskDto
                    >(EditingTask);
                    editTask.DefinedUserIds = SelectedUserIds;
                    await _missionTaskService.UpdateWithNavigationPropertiesAsync(
                        editTask,
                        EditingTaskId
                    );
                    HideEditModal();
                    await GetTasks();
                },
                ActionType.Update,
                true
            );
        }

        async Task OnChangeFileAtNewModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    NewFiles = null;

                    foreach (var item in e.GetMultipleFiles())
                    {
                        if (item.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                            throw new FailedOperation(
                                "File size is too big. please choose file have less " + BlazorSetting.Document_FILE_LENGTH_LIMIT.ToString()
                            );
                    }

                    NewFiles = e.GetMultipleFiles();
                },
                ActionType.UploadFile
            );
        }

        async Task OnChangeFileAtEditingModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    EditFiles = null;
                    foreach (var item in e.GetMultipleFiles())
                    {
                        if (item.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                            throw new FailedOperation(
                                "File size is too big. please choose file have less " + BlazorSetting.Document_FILE_LENGTH_LIMIT.ToString()
                            );
                    }

                    EditFiles = e.GetMultipleFiles();
                },
                ActionType.UploadFile
            );
        }

        List<MissionTaskWithNavPropertiesDto> GetTaskByStatus(TaskStatusType item)
        {
            return TasksDto.Where(x => x.MissionTask.TaskStatusType == item).ToList();
        }

        public bool AnyTaskByStatus(TaskStatusType item)
        {
            return TasksDto.Any(x => x.MissionTask.TaskStatusType == item);
        }

        async Task SendComment()
        {
            if (!NewComment.Content.IsNullOrWhiteSpace())
            {
                await InvokeAsync(
                    async () =>
                    {
                        var comment = await _commentService.CreateAsync(NewComment);
                        NewComment.Content = "";
                        CommentsDto.AddFirst(
                            new CommentWithNavPropertiesDto()
                            {
                                User = new UserIdentityDto()
                                {
                                    FullName = "You commented",
                                    Id = await GetUserIdAsync()
                                },
                                Comment = comment
                            }
                        );
                    },
                    ActionType.Create
                );
            }
        }

        public Color SetColorByFileExtension(string ext)
        {
            switch (ext)
            {
                case ".pdf":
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

            var item = EditingTask.Files.FirstOrDefault(x => x.Id == id);
            EditingTask.Files.Remove(item);
        }

        async Task DownloadFile(StaticFileDto item)
        {
            await JS.InvokeVoidAsync("downloadDifferentDomain", item.URL, item.Name);
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await InvokeAsync(
                    async () =>
                    {
                        var userId = await GetUserIdAsync();
                        if (!TasksDto.Any(x => x.MissionTask.CreatedBy == userId))
                        {
                            throw new UnauthorizedOperationException(
                                "Bạn không có quyền đề xóa công việc này"
                            );
                        }

                        await _missionTaskService.DeleteAsync(id);
                        await GetTasks();
                    },
                    ActionType.Delete,
                    true
                );
            }
        }

        void ClosedChip(Guid id)
        {
            SelectedUserIds.Remove(id);
        }

        Func<
            MissionTaskWithNavPropertiesDto,
            RadzenDropZone<MissionTaskWithNavPropertiesDto>,
            bool
        > ItemSelector = (item, zone) =>
            item.MissionTask.TaskStatusType == (TaskStatusType)zone.Value; // && item.TaskStatusType != TaskStatusType.Deleted;

        //Func<RadzenDropZoneItemEventArgs<MissionTaskWithNavPropertiesDto>, bool> CanDrop =
        //    request =>
        //    {
        //        // Allow item drop only in the same zone, in "Deleted" zone or in the next/previous zone.
        //        return request.FromZone == request.ToZone
        //            || (TaskStatusType)request.ToZone.Value == TaskStatusType.Rejected
        //            || Math.Abs(
        //                (int)request.Item.MissionTask.TaskStatusType - (int)request.ToZone.Value
        //            ) == 1;
        //    };

        void OnItemRender(RadzenDropZoneItemRenderEventArgs<MissionTaskWithNavPropertiesDto> args)
        {
            // Customize item appearance
            //if (args.Item.Name == "Task2")
            //{
            //    args.Attributes["draggable"] = "false";
            //    args.Attributes["style"] = "cursor:not-allowed";
            //    args.Attributes["class"] = "rz-card rz-variant-flat rz-background-color-primary-lighter rz-color-on-primary-lighter";
            //}
            //else
            //{
            //}
            //args.Attributes["class"] =
            //    "rz-card rz-variant-filled rz-background-color-primary-light rz-color-on-primary-light";

            //// Do not render item if deleted
            // args.Visible = args.Item.TaskStatusType != TaskStatusType.de;
        }

        async Task OnDrop(RadzenDropZoneItemEventArgs<MissionTaskWithNavPropertiesDto> args)
        {
            IsVisible = true;
            if (args.FromZone != args.ToZone)
            {
                // update item zone
                args.Item.MissionTask.TaskStatusType = (TaskStatusType)args.ToZone.Value;
                EditingTask = ObjectMapper.Map<MissionTaskDto, UpdateProjectTaskViewModel>(args.Item.MissionTask);
                EditingTask.ModifyBy = await GetUserIdAsync();
                EditingTask.DefinedUserIds = args.Item.AssignedUsers.Select(x => x.Id).ToList();

                var editTask = ObjectMapper.Map<
                        UpdateProjectTaskViewModel,
                        UpdateMissionTaskDto
                    >(EditingTask);
                EditingTaskId = args.Item.MissionTask.Id;

                await _missionTaskService.UpdateWithNavigationPropertiesAsync(
                      editTask,
                      EditingTaskId
                  );
            }

            if (args.ToItem != null && args.ToItem != args.Item)
            {
                // reorder items in same zone or place the item at specific index in new zone
                TasksDto.Remove(args.Item);
                TasksDto.Insert(TasksDto.IndexOf(args.ToItem), args.Item);
            }

            IsVisible = false;

        }
        async void ExportData()
        {
            var rows = new List<TaskRowExcel>();
            int i = 0;
            TimeSpan difference;
            foreach (var item in TasksDto)
            {
                i++;
                rows.Add(
                    new TaskRowExcel()
                    {
                        No = i.ToString(),
                        Name = item.MissionTask.Name,
                        Description = item.MissionTask.Description,
                        TaskStatus = L[$"Enum:TaskStatusType:{(int)item.MissionTask.TaskStatusType}"],
                        Priority = L[$"Enum:PriorityType:{(int)item.MissionTask.Priority}"],
                        ProjectName = item.ProjectName,
                        StartDate = item.MissionTask.StartDate.ToDate(),
                        EndDate = item.MissionTask.EndDate.ToDate(),
                        TotalTime = (difference = item.MissionTask.EndDate - item.MissionTask.StartDate).ToString(),
                        CreatedBy = item.MissionTask.CreatedBy.ToString(),
                        Members = ConnectTogetherString(
                            item.AssignedUsers.Select(x => x.FullName).ToList()
                        ),

                    }
                );
            }
            var bytes = ExportHelper.GenerateDocumentExcelBytes(rows, L, typeof(TaskRowExcel));
            await _downloadFileService.DownloadFileAsync(bytes, "xlsx", "my-task-report");
        }
        public class TaskRowExcel
        {
            public string No { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string TaskStatus { get; set; }
            public string Priority { get; set; }
            public string ProjectName { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public string TotalTime { get; set; }
            public string CreatedBy { get; set; }
            //public string Department { get; set; }
            public string Members { get; set; }
        }
        public string ConnectTogetherString(List<string> values)
        {
            string result = "";
            foreach (var item in values)
            {
                result += item + ",";
            }

            return result;
        }
    }
}
