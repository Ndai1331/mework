using Contract.Identity.UserManager;
using Contract.TaskTemplates;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Radzen;

namespace WebClient.Pages.Admin
{
    public partial class TaskTemplate
    {
        public List<TaskTemplateDto> TaskTemplates { get; set; } = new List<TaskTemplateDto>();
        public TaskTemplatePagingDto Filter { get; set; } = new TaskTemplatePagingDto();

        [Inject]
        Blazorise.IMessageService _messageService { get; set; }
        public string HeaderTitle { get; set; } = "";
        public bool IsLoading { get; set; } = true;
        public IEnumerable<UserIdentityDto> Users { get; set; } = new List<UserIdentityDto>();
        public bool IsAdmin { get; set; }
        public int TotalItem { set; get; } = 0;
        public int DefaultPageSize { set; get; } = 20;
        public IEnumerable<int> PageSizeOptions = new int[] { 5, 10, 20, 30 };

        public TaskTemplate() { }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                IsLoading = true;
                await InvokeAsync(
                    async () =>
                    {
                        HeaderTitle = L["TaskTemplate"];
                        Filter.Take = DefaultPageSize;
                        await GetTemplates();
                        var roles = await GetUserRolesAsync();
                        if (roles.Contains("ADMIN"))
                        {
                            IsAdmin = true;
                        }
                        IsLoading = false;
                        StateHasChanged();
                    },
                    ActionType.LoadData,
                    false
                );
            }
        }

        public async Task GetTemplates(LoadDataArgs? args = null)
        {
            IsLoading = true;
            if (!IsAdmin)
            {
                Filter.CreateById = await GetUserIdAsync();
            }

            if (args != null)
            {
                DefaultPageSize = args.Top ?? 20;
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? DefaultPageSize;

                if (args.Filters != null)
                {
                    Filter.Note = null;
                    Filter.TaskName = null;

                    foreach (var filter in args.Filters)
                    {
                        if (nameof(Filter.ProjectName) == filter.Property)
                            Filter.ProjectName = (string)filter.FilterValue;

                        if (nameof(Filter.Note) == filter.Property)
                            Filter.Note = (string)filter.FilterValue;

                        if (nameof(Filter.TaskName) == filter.Property)
                            Filter.TaskName = (string)filter.FilterValue;
                    }
                }
            }

            var result = await _taskTemplateService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                TaskTemplates = result.Data;
                TotalItem = result.TotalItems != null ? result.TotalItems.Value : 0;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }

            IsLoading = false;
        }

        public async Task Delete(Guid id)
        {
            await InvokeAsync(
                async () =>
                {
                    await _taskTemplateService.DeleteAsync(id);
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

        async Task CreateOrUpdate(Guid? id)
        {
            _navigationManager.NavigateTo($"/create-update-task-template/{id.ToString()}");
        }

        public Color SetColorByStatus(TaskStatusType taskStatus)
        {
            switch (taskStatus)
            {
                case TaskStatusType.Pending:
                {
                    return Color.Warning;
                }
                case TaskStatusType.InProcess:
                {
                    return Color.Info;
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
    }
}
