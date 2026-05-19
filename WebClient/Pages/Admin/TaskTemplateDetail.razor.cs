using Blazorise.Bootstrap;
using Contract.Identity.UserManager;
using Contract.ProjectTemplates;
using Contract.TaskTemplates;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class TaskTemplateDetail
    {
        public List<ProjectTemplateDto> ProjectTemplates { get; set; } =
            new List<ProjectTemplateDto>();

        public TaskTemplateRequest CreateOrUpdateTaskTemplateReq { get; set; } =
            new TaskTemplateRequest();

        public ProjectTemplatePagingDto Filter { get; set; } = new ProjectTemplatePagingDto();
        public List<Guid> SelectedUserIds = new List<Guid>();

        [Inject]
        Blazorise.IMessageService _messageService { get; set; }
        public Modal CreateUpdateModal;
        public string HeaderTitle { get; set; } = "";
        public bool IsLoading { get; set; } = true;
        public IEnumerable<UserIdentityDto> Users { get; set; } = new List<UserIdentityDto>();
        public Guid UserId { set; get; }

        [Parameter]
        public string? Id { get; set; }
        public IBrowserFile? NewFile { get; set; }
        TabPosition tabPosition = TabPosition.Top;

        public TaskTemplateDetail() { }

        protected override async Task OnInitializedAsync()
        {
            Guid id = Guid.Parse(Id);
            if (id != Guid.Empty)
            {
                var taskResult = await _taskTemplateService.GetById(id);
                if (taskResult.IsSuccess && taskResult.Data != null)
                {
                    CreateOrUpdateTaskTemplateReq = ObjectMapper.Map<
                        TaskTemplateDto,
                        TaskTemplateRequest
                    >(taskResult.Data);
                }
            }
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                IsLoading = true;
                await InvokeAsync(
                    async () =>
                    {
                        HeaderTitle = L["ProjectTemplateDetail"];

                        await GetUsers();
                        await GetTemplates();
                        UserId = await GetUserIdAsync();
                        IsLoading = false;
                        StateHasChanged();
                    },
                    ActionType.LoadData,
                    false
                );
            }
        }

        public async Task GetTemplates()
        {
            var result = await _projectTemplateService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                ProjectTemplates = result.Data;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }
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

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoNotPatientAsync();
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
            IsLoading = false;
        }

        public async Task Delete(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(
                async () =>
                {
                    await _projectTemplateService.DeleteAsync(id);
                },
                ActionType.Delete,
                true
            );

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
            _navigationManager.NavigateTo($"/my-task-template");
        }

        public Color SetColorByStatus(ProjectStatusType taskStatus)
        {
            switch (taskStatus)
            {
                case ProjectStatusType.Pending:
                {
                    return Color.Warning;
                }
                case ProjectStatusType.InProcess:
                {
                    return Color.Info;
                }

                case ProjectStatusType.Rejected:
                {
                    return Color.Error;
                }

                case ProjectStatusType.Completed:
                {
                    return Color.Success;
                }
                case ProjectStatusType.Overdue:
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

        void OnChange(int index)
        {
            System.Console.WriteLine($"Tab with index {index} was selected.");
        }
    }
}
