using Blazorise;
using Contract.Appointments;
using Contract.Base;
using Contract.BloodPressures;
using Contract.Departments;
using Contract.Identity.UserManager;
using Contract.ProjectTemplates;
using Contract.Services;
using Contract.Signs.SignGroups;
using Contract.Signs.SignTemplates;
using Contract.Specialties;
using Core.Enum;
using Core.Extension;
using Domain.Identity.Users;
using Domain.ProjectTemplates;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Newtonsoft.Json;
using Radzen;
using System.Collections.Generic;
using WebClient;
using WebClient.Exceptions;
using WebClient.Pages;
using WebClient.Pages.Admin;
using WebClient.Pages.Admin.Signs;
using WebClient.Setting;

namespace WebClient.Pages.Admin.Signs
{
    public partial class SignTemplate
    {
        public string HeaderTitle;

        public List<SignTemplateDto> SignTemplateList { get; set; } = new List<SignTemplateDto>();
        public CreateUpdateSignTemplateDto CreateUpdateSignTemplate { get; set; } = new CreateUpdateSignTemplateDto();
        public bool IsLoading { get; set; } = true;
        public bool IsProcessing { get; set; } = false;
        public Modal CreateOrUpdateModal;
        public string CreateUpdateTitle { get; set; } = "Create Sign template";

        public int? SelectedSignTemplateId { get; set; }

        public List<DepartmentDto> CloneDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> SelectionHierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> HierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public List<SignGroupDto> SignGroups { get; set; } = new List<SignGroupDto>();
        public List<DropDownListBase<ApprovalProcess>> ApprovalProcesses { get; set; } = new List<DropDownListBase<ApprovalProcess>>();
        public List<UserDto> Users { get; set; } = new List<UserDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();

        public IBrowserFile? UploadFile { get; set; }
        public Guid? CurUserId { get; set; }

        public string? DepartmentFilter { get; set; }

        [Inject] IMessageService _messageService { get; set; }

        public SignTemplate()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["SignTemplate"];
                    IsLoading = false;

                    ApprovalProcesses = new List<DropDownListBase<ApprovalProcess>> {
                        new DropDownListBase<ApprovalProcess>()
                        {
                            Text = L[$"ApprovalProcess.{ApprovalProcess.OnlyOneApprover}"],
                            Value = ApprovalProcess.OnlyOneApprover
                        },
                        new DropDownListBase<ApprovalProcess>()
                        {
                            Text = L[$"ApprovalProcess.{ApprovalProcess.SequenceApprover}"],
                            Value = ApprovalProcess.SequenceApprover
                        }
                    };

                    CurUserId = await GetUserIdAsync();
                    await GetSignTemplates();
                    await GetDepartments();
                    await GetGroups(new LoadDataArgs());
                    await GetUserByFilters();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }


        async Task GetSignTemplates()
        {
            SignTemplateList = await _signTemplateService.GetAllAsync();
        }

        public async Task ShowCreateOrUpdateModal(int? id = null)
        {
            IsProcessing = false;

            SelectedSignTemplateId = id;
            CreateUpdateSignTemplate = new CreateUpdateSignTemplateDto();
            SelectedDepartments = new List<DepartmentDto>();
            UploadFile = null;
            CreateUpdateTitle = $"{L["Create"]} {L["SignTemplate"]}";

            if (id.HasValue)
            {
                var signTemplate = await _signTemplateService.GetByIdAsync(id.Value);

                if (signTemplate == null)
                    throw new FailedOperation(L["DataNotFound"]);

                CreateUpdateSignTemplate = ObjectMapper.Map<SignTemplateDto, CreateUpdateSignTemplateDto>(signTemplate);
                CreateUpdateTitle = $"{L["Update"]} {L["SignGroup"]}";
            }

            CreateUpdateSignTemplate.CreatedBy = CurUserId;
            CreateUpdateSignTemplate.ModifiedBy = CurUserId;

            if (CreateUpdateSignTemplate.Departments == null)
                CreateUpdateSignTemplate.Departments = new List<SignTemplateDepartmentDto>();

            if (CreateUpdateSignTemplate.Signers == null)
                CreateUpdateSignTemplate.Signers = new List<SignTemplateSignerDto>();

            if (CreateUpdateSignTemplate.Departments.Any())
            {
                SelectedDepartments = Departments.Where(x => CreateUpdateSignTemplate.Departments.Any(s => s.DepartmentId == x.Id || x.ChildDepartment.Any(c => c.Id == s.DepartmentId)));
            }

            if (CreateUpdateSignTemplate.Signers.Any())
            {
                var selectedUser = CreateUpdateSignTemplate.Signers
                    .Where(x => !Users.Any(c => c.Id == x.UserId))
                    .Select(x => new UserDto()
                    {
                        Id = x.UserId,
                        FullName = x.Fullname
                    })
                    .ToList();
                if (selectedUser.Any())
                    Users.AddRange(selectedUser);
            }

            DepartmentFilter = default;
            UpdateFilterDepartment();

            StateHasChanged();
            CreateOrUpdateModal.Show();
        }

        public void HideCreateOrUpdateModal()
        {
            CreateOrUpdateModal.Hide();
        }

        public async Task OnCreateUpdateSignTemplate()
        {
            IsProcessing = true;

            var DepartmentIds = (SelectedDepartments.OfType<DepartmentDto>())
                        .Where(x => x.ChildDepartment.Count == 0)
                        .Select(x => x.Id).ToList();

            if (UploadFile != null)
            {
                await InvokeAsync(
                    async () =>
                    {
                        if (UploadFile.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                            throw new FailedOperation(@L["FileSoBig"]);
                        var fileDto = await _uploadService.UploadDocumentFile(UploadFile);
                        if (fileDto != null)
                        {
                            CreateUpdateSignTemplate.AbsolutePath = fileDto.Path;
                            CreateUpdateSignTemplate.FileName = fileDto.FileName;
                            CreateUpdateSignTemplate.Extentions = fileDto.Extension;
                            CreateUpdateSignTemplate.URL = fileDto.Url;

                        }
                    },
                    ActionType.UploadFile,
                    true
                );
            }

            await InvokeAsync(
                async () =>
                {
                    if (!CreateUpdateSignTemplate.Signers.Any())
                        throw new FailedOperation(@L["SignerNotFound"]);

                    if (CreateUpdateSignTemplate.SignGroupId == 0)
                        throw new FailedOperation(@L["SignerGroupNotFound"]);

                    if (string.IsNullOrEmpty(CreateUpdateSignTemplate.AbsolutePath))
                        throw new FailedOperation(L["SignTemplateNotFound"]);

                    CreateUpdateSignTemplate.Departments = DepartmentIds
                        .Select(c => new SignTemplateDepartmentDto()
                        {
                            DepartmentId = c,
                            SignTemplateId = SelectedSignTemplateId ?? 0,
                            Id = CreateUpdateSignTemplate.Departments.FirstOrDefault(x => x.DepartmentId == c)?.Id ?? 0
                        })
                        .ToList();

                    if (SelectedSignTemplateId.HasValue)
                    {
                        await _signTemplateService.UpdateAsync(CreateUpdateSignTemplate, SelectedSignTemplateId.Value);
                    }
                    else
                    {
                        await _signTemplateService.CreateAsync(CreateUpdateSignTemplate);
                    }

                    HideCreateOrUpdateModal();
                    await GetSignTemplates();
                },
                SelectedSignTemplateId.HasValue ? ActionType.Update : ActionType.Create,
                true
            );

            IsProcessing = false;
        }

        public async Task ShowConfirmMessage(int id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteSignTemplate(id);
            }
        }

        public async Task DeleteSignTemplate(int id)
        {
            await InvokeAsync(async () =>
            {
                HideCreateOrUpdateModal();
                await _signTemplateService.DeleteAsync(id);
                await GetSignTemplates();
            }, ActionType.Delete, true);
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
            StateHasChanged();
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


        public async Task GetGroups(LoadDataArgs args)
        {
            SignGroups = await _signGroupService.GetAllAsync();
            StateHasChanged();
        }

        async Task OnChangeFileAtNewModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    UploadFile = null;
                    UploadFile = e.File;

                    if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                        throw new FailedOperation(@L["FileSoBig"]);
                },
                ActionType.UploadFile
            );
        }

        void AddNewApprover()
        {
            int maxId = 0;
            if (CreateUpdateSignTemplate.Signers.Count > 0)
                maxId = CreateUpdateSignTemplate.Signers.Select(x => x.Id > 0 ? x.Id : x.Index).Max(x => x);
            CreateUpdateSignTemplate.Signers.Add(new SignTemplateSignerDto()
            {
                Index = maxId + 1
            });
        }

        void RemoveSigner(int id)
        {
            CreateUpdateSignTemplate.Signers = CreateUpdateSignTemplate.Signers.Where(x => (x.Id > 0 ? x.Id : x.Index) != id).ToList();
        }

        public async Task GetUserByFilters(string? filter = default, bool isRequiredSignImageOny = false)
        {
            var result = await _userManagerService.GetListByFilterAsync(new UserFilterPagingModel()
            {
                Skip = 0,
                Take = 10,
                RoleIds = null,
                Phones = null,
                ProvinceId = null,
                DistrictId = null,
                Gender = null,
                DobFrom = null,
                DobTo = null,
                FilterText = filter,
                IsRequiredSign = true,
                IsRequiredSignImageOnly = isRequiredSignImageOny
            });

            if (result.IsSuccess)
            {
                Users = result.Data;
                StateHasChanged();
            }
        }

        public async void UpdateFilterDepartment()
        {
            var cloneDepartments = Departments.CloneList();
            if (string.IsNullOrEmpty(DepartmentFilter))
            {
                CloneDepartments = cloneDepartments;
            }
            else
            {
                CloneDepartments = cloneDepartments
                    .Where(x =>
                        x.Name.ToLower().Contains(DepartmentFilter.ToLower())
                        || cloneDepartments.Any(c => (x.Id == c.ParentCode || c.Id == x.ParentCode) && c.Name.ToLower().Contains(DepartmentFilter.ToLower()))
                    )
                    .ToList();
            }

            var roots = CloneDepartments.Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfDepartments(item, 0, SelectionHierarchicalDepartments);
            }

            HierarchicalDepartments = CloneDepartments;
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

            var olderSelectedDepartments = (SelectedDepartments.OfType<DepartmentDto>());
            SelectedDepartments = cloneDepartments.Where(x =>
                    olderSelectedDepartments.Any(s => s.Id == x.Id)
                    || (
                        x.ChildDepartment.Count() == olderSelectedDepartments.Count(c => c.ParentCode == x.Id)
                        && x.ChildDepartment.Count() > 0
                    )
                );
            StateHasChanged();
        }

        void DepartmentFilterChanged(object value)
        {
            DepartmentFilter = value?.ToString();
            UpdateFilterDepartment();
        }
    }
}