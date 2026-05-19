using Blazorise.Bootstrap;
using Contract.Identity.UserManager;
using Contract.ProjectTemplates;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using Radzen;

namespace WebClient.Pages.Admin
{
    public partial class ProjectTemplateDetail
    {
        public ProjectTemplateRequest CreateOrUpdateProjectTemplateReq { get; set; } =
            new ProjectTemplateRequest();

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
        public bool disableTaskTemplate { set; get; } = true;

        public ProjectTemplateDetail() { }

        protected override async Task OnInitializedAsync()
        {
            Guid id = Guid.Parse(Id);
            if (id != Guid.Empty)
            {
                var result = await _projectTemplateService.GetById(id);
                if (result.IsSuccess)
                {
                    CreateOrUpdateProjectTemplateReq = ObjectMapper.Map<
                        ProjectTemplateDto,
                        ProjectTemplateRequest
                    >(result.Data);
                }
                else
                {
                    NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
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
                        UserId = await GetUserIdAsync();
                        IsLoading = false;
                        StateHasChanged();
                    },
                    ActionType.LoadData,
                    false
                );
            }
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoNotPatientAsync();
        }

        public async Task CreateOrUpdate()
        {
            IsLoading = true;

            CreateOrUpdateProjectTemplateReq.ProjectTemplateMemberIds = string.Join(
                ",",
                CreateOrUpdateProjectTemplateReq.ProjectTemplateMemberGuids.Select(x =>
                    x.ToString()
                )
            );

            if (
                CreateOrUpdateProjectTemplateReq.Id.HasValue
                && CreateOrUpdateProjectTemplateReq.Id.Value != Guid.Empty
            )
            {
                await InvokeAsync(
                    async () =>
                    {
                        var result = await _projectTemplateService.UpdateAsync(
                            CreateOrUpdateProjectTemplateReq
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
                        CreateOrUpdateProjectTemplateReq.CreatedByUserId = UserId;
                        var result = await _projectTemplateService.CreateAsync(
                            CreateOrUpdateProjectTemplateReq
                        );

                        if (result.IsSuccess)
                        {
                            Id = result.Data.ToString();
                        }
                    },
                    ActionType.Create,
                    true
                );
            }
            IsLoading = false;

            _navigationManager.NavigateTo($"/create-update-project-template/{Id}");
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
            _navigationManager.NavigateTo($"/my-project-template");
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
