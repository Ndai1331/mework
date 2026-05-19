using Contract.Identity.UserManager;
using Contract.ProjectTemplates;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using Radzen;
using WebClient.Components;

namespace WebClient.Pages.Admin
{
    public partial class ProjectTemplate
    {

        public Dictionary<string, BlazorDateRangePicker.DateRange> DateRanges { get; set; } = new Dictionary<string, BlazorDateRangePicker.DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public List<ProjectTemplateDto> ProjectTemplates { get; set; } =
            new List<ProjectTemplateDto>();
        public ProjectTemplatePagingDto Filter { get; set; } = new ProjectTemplatePagingDto();

        [Inject]
        Blazorise.IMessageService _messageService { get; set; }
        public string HeaderTitle { get; set; } = "";
        public bool IsLoading { get; set; } = true;
        public IEnumerable<UserIdentityDto> Users { get; set; } = new List<UserIdentityDto>();
        public bool IsAdmin { get; set; }
        public int TotalItem { set; get; } = 0;
        public int DefaultPageSize { set; get; } = 20;
        public IEnumerable<int> PageSizeOptions = new int[] { 5, 10, 20, 30 };
        public List<StatusPanel> StatusPanels { get; set; } = new List<StatusPanel>();


        //Create Or Update
        public  Guid UserId { set; get; }
        public RZModel EditingModal;
        public ProjectTemplateRequest CreateOrUpdateProjectTemplateReq { get; set; } =
         new ProjectTemplateRequest();




        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                IsLoading = true;
                await InvokeAsync(
                    async () =>
                    {
                        HeaderTitle = L["ProjectTemplate"];
                        Filter.Skip = 0;
                        Filter.Take = 0;

                        UserId = await GetUserIdAsync();

                        var roles = await GetUserRolesAsync();
                        if (roles.Contains("ADMIN"))
                        {
                            IsAdmin = true;
                        }
                        else
                        {
                            Filter.CreateById = await GetUserIdAsync();
                        }

                        InitTime();
                        await GetTemplates();
                        GetUsers();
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
        public void CloseModel()
        {
            EditingModal.HideModel();
        }

        public async void ShowCreateOrEditingModal(ProjectTemplateDto item)
        {
            if (item != null)
            {
                CreateOrUpdateProjectTemplateReq = ObjectMapper.Map<
                  ProjectTemplateDto,
                  ProjectTemplateRequest
              >(item);

            }
            else
            {
                CreateOrUpdateProjectTemplateReq = new ProjectTemplateRequest(){};
            }

            await EditingModal.ShowModel();
            StateHasChanged();
        }

        public async Task CreateOrUpdate()
        {
            IsLoading = true;

            if(CreateOrUpdateProjectTemplateReq.ProjectTemplateMemberGuids != null &&
                CreateOrUpdateProjectTemplateReq.ProjectTemplateMemberGuids.Count  > 0)
            {
                CreateOrUpdateProjectTemplateReq.ProjectTemplateMemberIds = string.Join(
               ",",
               CreateOrUpdateProjectTemplateReq.ProjectTemplateMemberGuids.Select(x =>
                   x.ToString()
               )
           );

            }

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
                    },
                    ActionType.Create,
                    true
                );
            }

            CloseModel();
            await GetTemplates();
            IsLoading = false;

        }




        public async Task OnChangeSelectedStatus(object value)
        {
            await GetTemplates();
        }

        public async Task OnChangeSelectedPriority(object value)
        {
            await GetTemplates();
        }

        public async Task OnChangeSelectedDepartments(object value)
        {
            await GetTemplates();
        }

        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {
            if (value.Key == "Enter")
            {
                await GetTemplates();
            }
        }
        public async Task GetTemplates()
        {
            IsLoading = true;

            var result = await _projectTemplateService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                ProjectTemplates = result.Data;
                TotalItem = result.TotalItems != null ? result.TotalItems.Value : 0;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }

            IsLoading = false;
        }

        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
            await GetTemplates();
        }

        public bool AnyProjectByStatus(ProjectStatusType item)
        {

            return ProjectTemplates
                .Any(x => x.ProjectStatusType == item);
        }

        public async Task InitTime()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();
            //(Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);
            //đưa ngày lấy mẫu về 01/01/2021 - bắt đầu dùng phần mềm
            DateTime Default = Convert.ToDateTime("01/01/2023");
            Timeline.StartDay = Default;
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay, Timeline.EndDay);


            foreach (var item in Enum.GetValues(typeof(ProjectStatusType)))
            {
                StatusPanels.Add(new StatusPanel()
                {
                    ProjectStatus = (ProjectStatusType)item,
                    IsCollapsed = false
                });
            }
        }


        public async Task Delete(Guid id)
        {
            await InvokeAsync(
                async () =>
                {
                    await _projectTemplateService.DeleteAsync(id);
                    await GetTemplates();
                },
                ActionType.Delete,
                true
            );
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await Delete(id);
            }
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


        public void GoToTaskTemplateDetail(Guid id)
        {
            _navigationManager.NavigateTo($"project-template-task-template?projectTemplateId={id}");
        }
    }
}
