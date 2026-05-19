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
using Contract.ProjectTemplates;
using Contract.TaskTemplates;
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
    public partial class ProjectTemplateTaskTemplate
    {
        
        public ProjectTemplateDto ProjectTemplate = new ProjectTemplateDto();
        public List<TaskTemplateDto> TaskTemplateDtos = new List<TaskTemplateDto>();
        public TaskTemplateRequest CreateOrUpdateTaskTemplateReq { get; set; } =
           new TaskTemplateRequest();

        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public List<Guid> SelectedUserIds = new List<Guid>();
        public List<CommentWithNavPropertiesDto> CommentsDto = new List<CommentWithNavPropertiesDto>();
        public string HeaderTitle;

        public List<StatusPanel> StatusPanels { get; set; } = new List<StatusPanel>();

        [Parameter]
        [SupplyParameterFromQuery(Name = "projectTemplateId")]
        public Guid ProjectTemplateId { get; set; }
        
        public ProjectTemplatePagingDto Filter { get; set; } = new ProjectTemplatePagingDto();


        [Inject]
        Blazorise.IMessageService _messageService { get; set; }
        public RZModel CreateOrEditModel;
        public bool IsLoading { get; set; } = true;
        public Guid UserId { set; get; }

        [Parameter]
        public string? Id { get; set; }
        public IBrowserFile? NewFile { get; set; }

        public bool IsCreator = false;
        public bool IsCompleted = false;


        protected override async Task OnInitializedAsync()
        {
            
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["ProjectTaskTemplate"];
                    await GetUsers();
                    foreach (var item in Enum.GetValues(typeof(TaskStatusType)))
                    {
                        StatusPanels.Add(new StatusPanel()
                        {
                            Status = (TaskStatusType)item,
                            IsCollapsed = false
                        });
                    }
                    if (ProjectTemplateId != Guid.Empty)
                    {
                        var result = await _projectTemplateService.GetById(ProjectTemplateId);
                        if (result.IsSuccess)
                        {
                            ProjectTemplate = result.Data;
                            CreateOrUpdateTaskTemplateReq.ProjectTemplateId = ProjectTemplateId;
                            await GetTask(ProjectTemplateId);
                        }
                        else
                        {
                            NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
                        }
                    }
                    else
                    {
                        NotifyMessage(NotificationSeverity.Error, "Not found project template", 2000);
                    }

                    IsLoading = false;
                    StateHasChanged();
                },ActionType.LoadData);
            
            }
        }


        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoNotPatientAsync();
        }

        public async Task GetTask(Guid pId)
        {
            var taskReulst = await _taskTemplateService.GetByProjectId(ProjectTemplateId);
            if (taskReulst.IsSuccess)
            {
                TaskTemplateDtos = taskReulst.Data;

                if (TaskTemplateDtos != null && TaskTemplateDtos.Count > 0)
                {
                    foreach (var item in TaskTemplateDtos)
                    {
                        item.TaskTemplateMemberFullName = Users.Where(x => item.TaskTemplateMemberGuids.Contains(x.Id)).Select(x => x.FullName).ToList();
                    }
                }
            }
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


        public async void ShowCreateOrEditingModal(TaskTemplateDto item)
        {
            if(item != null)
            {
                CreateOrUpdateTaskTemplateReq = ObjectMapper.Map<
                  TaskTemplateDto,
                  TaskTemplateRequest
              >(item);

            }
            else
            {
                CreateOrUpdateTaskTemplateReq = new TaskTemplateRequest()
                {
                    Priority = PriorityType.Normal,
                    TaskStatusType = TaskStatusType.Open,
                    ProjectTemplateId = ProjectTemplateId
                };
            }

            await CreateOrEditModel.ShowModel();
            StateHasChanged();
        }

        public void HideCreateOrEditModal()
        {
            CreateOrEditModel.HideModel();
        }



        async Task OnChangeFile(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                        throw new FailedOperation(@L["FileSoBig"]);

                    var files = await _uploadService.UploadTaskFiles(
                        new List<IBrowserFile>() { e.File }
                    );

                    CreateOrUpdateTaskTemplateReq.FileName = e.File.Name;
                    CreateOrUpdateTaskTemplateReq.FileId = files.FirstOrDefault();
                },
                ActionType.UploadFile
            );
        }


        public async Task CreateOrUpdateTask()
        {
            IsLoading = true;

            CreateOrUpdateTaskTemplateReq.TaskTemplateMemberIds = string.Join(
                ",",
                CreateOrUpdateTaskTemplateReq.TaskTemplateMemberGuids.Select(x => x.ToString())
            );

            if (
                CreateOrUpdateTaskTemplateReq.Id.HasValue
                && CreateOrUpdateTaskTemplateReq.Id.Value != Guid.Empty
            )
            {
                await InvokeAsync(
                    async () =>
                    {
                        var result = await _taskTemplateService.UpdateAsync(
                            CreateOrUpdateTaskTemplateReq
                        );
                    },
                    ActionType.Update,
                    true
                );
            }
            else
            {
                await InvokeAsync(
                    async () =>
                    {
                        CreateOrUpdateTaskTemplateReq.CreatedByUserId = UserId;
                        var result = await _taskTemplateService.CreateAsync(
                            CreateOrUpdateTaskTemplateReq
                        );
                        if (!result.IsSuccess)
                        {
                            NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
                        }
                    },
                    ActionType.Create,
                    true
                );
            }
            CreateOrEditModel.HideModel();
            await GetTask(ProjectTemplateId);
            IsLoading = false;
        }

        public async Task Delete(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(
                async () =>
                {
                    await _taskTemplateService.DeleteAsync(id);
                },
                ActionType.Delete,
                true
            );
            await GetTask(ProjectTemplateId);

            IsLoading = false;
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await Delete(id);
            }
        }

        void BackToView()
        {
            _navigationManager.NavigateTo($"/my-project-template");
        }



        List<TaskTemplateDto> GetTaskByStatus(TaskStatusType item)
        {
            return TaskTemplateDtos
                .Where(x => x.TaskStatusType == item).ToList();
        }

        public bool AnyTaskByStatus(TaskStatusType item)
        {

            return TaskTemplateDtos
                .Any(x => x.TaskStatusType == item);
        }

    }
}