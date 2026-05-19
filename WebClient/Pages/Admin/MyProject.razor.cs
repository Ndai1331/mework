using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorDateRangePicker;
using Blazorise;
using Contract.Departments;
using Contract.Identity.UserManager;
using Contract.Projects;
using Contract.ProjectTemplates;
using Core.Enum;
using Core.Extension;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Radzen;
using WebClient.Components;
using WebClient.Exceptions;
using Color = MudBlazor.Color;
using DateRange = BlazorDateRangePicker.DateRange;

namespace WebClient.Pages.Admin
{
    public partial class MyProject
    {
        public List<ProjectTemplateDto> ProjectTemplates { get; set; } =
            new List<ProjectTemplateDto>();

        public List<ProjectWithStatisticsDto> Projects = new List<ProjectWithStatisticsDto>();
        public ProjectFilter Filter = new ProjectFilter();
        public CreateUpdateProjectDto NewProject = new CreateUpdateProjectDto();

        public Guid? SelectedProjectTemplateId { set; get; }
        public Guid EditingProjectId { get; set; }
        public CreateUpdateProjectDto EditingProject = new CreateUpdateProjectDto();

        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();

        public List<Guid> SelectedUserIds = new List<Guid>();

        public RZModel CreateModal;
        public RZModel EditingModal;
        public string HeaderTitle;
        public List<DepartmentDto> CloneDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> SelectionHierarchicalDepartments { get; set; } =
            new List<DepartmentDto>();
        public List<DepartmentDto> HierarchicalDepartments { get; set; } =
            new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();

        [Inject]
        IMessageService _messageService { get; set; }

        public Dictionary<string, DateRange> DateRanges { get; set; } =
            new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);

        [Parameter]
        [SupplyParameterFromQuery(Name = "status")]
        public string? Status { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "startDay")]
        public DateTime? StarDay { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "endDay")]
        public DateTime? EndDay { get; set; }
        public bool IsCreator = false;
        public bool IsCompleted = false;

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                HeaderTitle = L["Project"];

                await InvokeAsync(
                    async () =>
                    {
                        await InitTime();
                        CheckHasValueQuery();
                        await GetProjects();
                        await GetDepartments();
                        await GetUsers();
                        await GetTemplates();
                        StateHasChanged();
                    },
                    ActionType.LoadData
                );
            }
        }

        public async Task GetTemplates()
        {
            var result = await _projectTemplateService.GetListAsync(new ProjectTemplatePagingDto());
            if (result.IsSuccess)
            {
                ProjectTemplates = result.Data;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }
        }

        public async Task OnChangedProjectTemplate()
        {
            if (SelectedProjectTemplateId != null)
            {
                var response = await _projectTemplateService.GetById(
                    SelectedProjectTemplateId.Value
                );
                if (response.IsSuccess && response.Data != null)
                {
                    var template = response.Data;
                    SelectedUserIds = template.ProjectTemplateMemberGuids;
                    NewProject.Name = template.ProjectName;
                    NewProject.Note = template.Note;
                    NewProject.ProjectStatusType = template.ProjectStatusType;
                    NewProject.Priority = template.Priority;
                    NewProject.EndDate = NewProject.StartDate.AddDays(template.TotalDay);
                    StateHasChanged();
                }
            }
        }

        public void CheckHasValueQuery()
        {
            if (!Status.IsNullOrWhiteSpace())
            {
                Filter.StatusType = (ProjectStatusType)
                    Enum.Parse(typeof(ProjectStatusType), Status);
            }

            if (StarDay.HasValue && EndDay.HasValue)
            {
                Filter.StartDay = StarDay;
                Filter.EndDay = EndDay;
            }
        }

        public async Task InitTime()
        {
            Filter.UserId = await GetUserIdAsync();
            (DateRanges, Timeline.StartDay, Timeline.EndDay) =
                await GetDateRangePickersWithDefault();
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
        }

        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
            await GetProjects();
        }

        public async Task GetProjects()
        {
            Projects = await _projectService.GetListWithNavPropertiesAsync(Filter);
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoAsync();
        }

        public async Task GetDepartments()
        {
            Departments = await _departmentService.GetListAsync();
            CloneDepartments = Departments.CloneList();
            var roots = CloneDepartments.Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfDepartments(item, 0, SelectionHierarchicalDepartments);
            }

            //

            HierarchicalDepartments = Departments;
            foreach (var item in HierarchicalDepartments)
            {
                var childDepartments = HierarchicalDepartments
                    .Where(x => x.ParentCode == item.Id)
                    .ToList();
                item.ChildDepartment = childDepartments;
            }

            HierarchicalDepartments = HierarchicalDepartments
                .Where(x => x.ParentCode == null)
                .ToList();
        }

        public void TransformHierarchicalTreeOfDepartments(
            DepartmentDto root,
            int level,
            List<DepartmentDto> hierarchicalIssuingAgencies
        )
        {
            var icon = SetSpaceByLevel(level);
            root.Name = icon + root.Name;
            hierarchicalIssuingAgencies.Add(root);
            var childNode = CloneDepartments.Where(x => x.ParentCode == root.Id);

            foreach (var item in childNode)
            {
                TransformHierarchicalTreeOfDepartments(
                    item,
                    level + 1,
                    hierarchicalIssuingAgencies
                );
            }
        }

        private static string? SetSpaceByLevel(int level)
        {
            var space = "";
            for (int i = 0; i < level; i++)
            {
                space += "-";
            }

            return space;
        }

        public async Task OnChangeSelectedStatus(object value)
        {
            await GetProjects();
        }

        public async Task OnChangeSelectedPriority(object value)
        {
            await GetProjects();
        }

        public async Task OnChangeSelectedDepartments(object value)
        {
            await GetProjects();
        }

        public async Task CreateProject()
        {
            await InvokeAsync(
                async () =>
                {
                    if (NewProject.StartDate > NewProject.EndDate)
                    {
                        throw new FailedOperation(
                            "ngày bắt đầu không thể lớn hơn ngày kết thúc.vui lòng kiểm tra lại"
                        );
                    }
                    if (!NewProject.DepartmentId.HasValue)
                    {
                        throw new FailedOperation("Chưa chỉ định bộ phận");
                    }
                    NewProject.MemberIds = SelectedUserIds.ToList();
                    NewProject.ProjectTemplateId = SelectedProjectTemplateId;
                    await _projectService.CreateWithAssignedUserAsync(NewProject);
                    await GetProjects();
                    HideNewModal();
                },
                ActionType.Create,
                true
            );
        }

        public async Task UpdateProject()
        {
            await InvokeAsync(
                async () =>
                {
                    if (EditingProject.StartDate > EditingProject.EndDate)
                    {
                        throw new FailedOperation(
                            "ngày bắt đầu không thể lớn hơn ngày kết thúc.vui lòng kiểm tra lại"
                        );
                    }
                    if (!EditingProject.DepartmentId.HasValue)
                    {
                        throw new FailedOperation("Chưa chỉ định bộ phận");
                    }
                    EditingProject.MemberIds = SelectedUserIds.ToList();
                    await _projectService.UpdateWithAssignedUserAsync(
                        EditingProject,
                        EditingProjectId
                    );
                    await GetProjects();
                    HideEditModal();
                },
                ActionType.Update,
                true
            );
        }

        public async void ShowNewModal()
        {
            SelectedUserIds = new List<Guid>();
            SelectedProjectTemplateId = null;
            NewProject = new CreateUpdateProjectDto();
            NewProject.CreatedBy = await GetUserIdAsync();
            await CreateModal.ShowModel();
        }

        public void HideNewModal()
        {
            CreateModal.HideModel();
        }

        public Task ShowEditingModal(ProjectWithStatisticsDto projectWithStatisticsDto)
        {
            CheckIsEdited(
                projectWithStatisticsDto.Project.ProjectStatusType,
                projectWithStatisticsDto.Project.CreatedBy
            );
            EditingProject.MemberIds = projectWithStatisticsDto
                .ProjectMember.Select(x => x.Id)
                .ToList();
            SelectedUserIds = EditingProject.MemberIds;
            EditingProjectId = projectWithStatisticsDto.Project.Id;
            EditingProject = ObjectMapper.Map<ProjectDto, CreateUpdateProjectDto>(
                projectWithStatisticsDto.Project
            );

            return EditingModal.ShowModel();
        }

        public void HideEditModal()
        {
            EditingModal.HideModel();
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

        void OnChangeNewDepartment(TreeEventArgs args)
        {
            var department = (DepartmentDto)args.Value;
            NewProject.DepartmentId = department.Id;
        }

        void OnChangeEditingDepartment(TreeEventArgs args)
        {
            if (!IsCompleted)
            {
                var department = (DepartmentDto)args.Value;
                EditingProject.DepartmentId = department.Id;
            }
        }

        async void CheckIsEdited(ProjectStatusType type, Guid createdBy)
        {
            IsCompleted = false;
            IsCreator = false;

            IsCompleted = CheckCompletedTask(type);
            IsCreator = await CheckIsCreator(createdBy);
        }

        bool CheckCompletedTask(ProjectStatusType type)
        {
            if (type == ProjectStatusType.Completed)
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

        public async Task ShowConfirmMessage(ProjectDto project)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await InvokeAsync(
                    async () =>
                    {
                        if (!await CheckIsCreator(project.CreatedBy))
                        {
                            throw new UnauthorizedOperationException(
                                "Bạn không có quyền đề xóa dự án này"
                            );
                        }

                        await _projectService.DeleteAsync(project.Id);
                        await GetProjects();
                    },
                    ActionType.Delete,
                    true
                );
            }
        }

        public void GoToDetail(Guid id)
        {
            _navigationManager.NavigateTo($"project-task?projectId={id}");
        }

        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {
            if (value.Key == "Enter")
            {
                await GetProjects();
            }
        }

        void ClosedChip(Guid id)
        {
            SelectedUserIds.Remove(id);
        }
    }
}
