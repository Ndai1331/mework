using Blazorise;
using Contract.Appointments;
using Contract.Base;
using Contract.BloodPressures;
using Contract.Departments;
using Contract.Identity.UserManager;
using Contract.ProjectTemplates;
using Contract.Services;
using Contract.Signs.SignatureApprovals;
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
using Syncfusion.Blazor.Inputs;
using WebClient;
using WebClient.Exceptions;
using WebClient.Pages;
using WebClient.Pages.Admin;
using WebClient.Pages.Admin.Signs;
using WebClient.Setting;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace WebClient.Pages.Admin.Signs
{
    public partial class Signature
    {
        public string HeaderTitle;

        public List<SignatureApprovalDto> SignatureApprovalList { get; set; } = new List<SignatureApprovalDto>();
        public int TotalItem { get; set; } = 0;
        public int DefaultPageSize { get; set; } = 20;
        SignatureApprovalFilter Filter = new SignatureApprovalFilter() { };

        public CreateUpdateSignatureApprovalDto CreateUpdateSignatureApproval { get; set; } = new CreateUpdateSignatureApprovalDto();
        public Guid? SelectedSignatureApprovalId { get; set; }

        public int? SelectedSignTemplateId { get; set; }

        public bool IsLoading { get; set; } = true;
        public bool IsProcessing { get; set; } = false;
        public bool IsReadonly { get; set; } = false;
        public Modal CreateOrUpdateModal;
        public string CreateUpdateTitle { get; set; } = "Create Sign template";

        public int? SelectedSignGroupId { get; set; }

        public List<DepartmentDto> CloneDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> SelectionHierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> HierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public List<SignTemplateDto> SignTemplates { get; set; } = new List<SignTemplateDto>();
        public List<DropDownListBase<ApprovalProcess>> ApprovalProcesses { get; set; } = new List<DropDownListBase<ApprovalProcess>>();
        public List<DropDownListBase<ApprovalStatus>> SignStatus { get; set; } = new List<DropDownListBase<ApprovalStatus>>();
        public List<UserDto> Users { get; set; } = new List<UserDto>();
        public List<UserDto> SignerUsers { get; set; } = new List<UserDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();

        public List<Guid> SelectedNotificationUserIds { get; set; } = new List<Guid>();
        public Guid SelectedProcesserId { get; set; } = Guid.Empty;

        public IBrowserFile? UploadFile { get; set; }
        public List<IBrowserFile>? UploadFiles { get; set; }

        public Guid CurUserId { get; set; } = Guid.Empty;
        public string CurUserFullName { get; set; } = string.Empty;
        public int CompanyId { get; set; }

        [Inject] IMessageService _messageService { get; set; }

        public Signature()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["SignatureApproval"];
                    IsLoading = false;

                    ApprovalProcesses = new List<DropDownListBase<ApprovalProcess>> {
                        new DropDownListBase<ApprovalProcess>()
                        {
                            Text = L[$"ApprovalProcess.{ApprovalProcess.OnlyOneApprover}"],
                            Value = ApprovalProcess.OnlyOneApprover
                        },
                        new DropDownListBase<ApprovalProcess>()
                        {
                            Text = L[$"ApprovalProcess.{ApprovalProcess.AllApprover}"],
                            Value = ApprovalProcess.AllApprover
                        },
                        new DropDownListBase<ApprovalProcess>()
                        {
                            Text = L[$"ApprovalProcess.{ApprovalProcess.SequenceApprover}"],
                            Value = ApprovalProcess.SequenceApprover
                        }
                    };
                    SignStatus = new List<DropDownListBase<ApprovalStatus>> {
                        new DropDownListBase<ApprovalStatus>()
                        {
                            Text = L[$"ApprovalStatus.{ApprovalStatus.Draft}"],
                            Value = ApprovalStatus.Draft
                        },
                        new DropDownListBase<ApprovalStatus>()
                        {
                            Text = L[$"ApprovalStatus.{ApprovalStatus.Pending}"],
                            Value = ApprovalStatus.Pending
                        },
                        new DropDownListBase<ApprovalStatus>()
                        {
                            Text = L[$"ApprovalStatus.{ApprovalStatus.Approved}"],
                            Value = ApprovalStatus.Approved
                        },
                        new DropDownListBase<ApprovalStatus>()
                        {
                            Text = L[$"ApprovalStatus.{ApprovalStatus.Rejected}"],
                            Value = ApprovalStatus.Rejected
                        },
                        new DropDownListBase<ApprovalStatus>()
                        {
                            Text = L[$"ApprovalStatus.{ApprovalStatus.Returned}"],
                            Value = ApprovalStatus.Returned
                        }
                    };

                    CurUserId = await GetUserIdAsync();
                    CurUserFullName = await GetFullnameUserAsync();
                    CompanyId = await GetCompanyIdAsync();
                    await GetSignatures(null);
                    await GetDepartments();
                    await GetTemplates(null);
                    await GetUserByFilters(null);
                    await GetUserSignByFilters(null);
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

        async Task GetSignatures(LoadDataArgs? args = null)
        {
            IsLoading = true;
            Filter.Skip = args?.Skip ?? 0;
            Filter.Take = args?.Top ?? DefaultPageSize;
            Filter.UserId = CurUserId;


            if (args != null && args.Filters != null)
            {
                Filter.Code = null;
                Filter.Name = null;
                Filter.Note = null;
                Filter.ApprovalDate = null;
                Filter.SignedDate = null;
                Filter.DepartmentName = null;
                Filter.Fullname = null;
                Filter.ApprovalProcess = null;
                Filter.Status = null;

                foreach (var filter in args.Filters)
                {
                    if (nameof(Filter.Code) == filter.Property)
                        Filter.Code = (string)filter.FilterValue;

                    if (nameof(Filter.Name) == filter.Property)
                        Filter.Name = (string)filter.FilterValue;

                    if (nameof(Filter.Note) == filter.Property)
                        Filter.Note = (string)filter.FilterValue;

                    if (nameof(Filter.ApprovalDate) == filter.Property)
                        Filter.ApprovalDate = (DateTime)filter.FilterValue;

                    if (nameof(Filter.SignedDate) == filter.Property)
                        Filter.SignedDate = (DateTime)filter.FilterValue;

                    if (nameof(Filter.DepartmentName) == filter.Property)
                        Filter.DepartmentName = (string)filter.FilterValue;

                    if (nameof(Filter.Fullname) == filter.Property)
                        Filter.Fullname = (string)filter.FilterValue;

                    if (nameof(Filter.ApprovalProcess) == filter.Property)
                        Filter.ApprovalProcess = (ApprovalProcess)filter.FilterValue;

                    if (nameof(Filter.Status) == filter.Property)
                        Filter.Status = (ApprovalStatus)filter.FilterValue;
                }
            }

            var result = await _signatureService.GetAllAsync(Filter);
            if (result.IsSuccess)
            {
                SignatureApprovalList = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;
        }

        public async Task ShowCreateOrUpdateModal(Guid? id = null, bool isReadonly = false)
        {
            IsProcessing = false;
            SelectedSignatureApprovalId = id;
            IsReadonly = isReadonly;
            UploadFile = null;
            UploadFiles = null;
            SelectedDepartments = new List<DepartmentDto>();
            CreateUpdateTitle = $"{L["Create"]} {L["Signature"]}";
            CreateUpdateSignatureApproval = new CreateUpdateSignatureApprovalDto();

            CreateUpdateSignatureApproval.UserId = CurUserId;

            if (!Users.Any(x => x.Id == CurUserId))
            {
                Users.Add(new UserDto()
                {
                    Id = CurUserId,
                    FullName = CurUserFullName
                });
            }

            if (id.HasValue)
            {
                var signatureData = await _signatureService.GetByIdAsync(id.Value);

                if (signatureData == null)
                {
                    NotifyMessage(NotificationSeverity.Error, L["DataNotFound"], 2000);
                    return;
                }

                CreateUpdateSignatureApproval = ObjectMapper.Map<SignatureApprovalDto, CreateUpdateSignatureApprovalDto>(signatureData);
                CreateUpdateTitle = $"{L["Update"]} {L["SignGroup"]}";
            }

            CreateUpdateSignatureApproval.CreatedBy = CurUserId;
            CreateUpdateSignatureApproval.ModifiedBy = CurUserId;

            if (CreateUpdateSignatureApproval.Departments == null)
                CreateUpdateSignatureApproval.Departments = new List<SignatureApprovalDepartmentDto>();

            if (CreateUpdateSignatureApproval.Signers == null)
                CreateUpdateSignatureApproval.Signers = new List<SignatureApprovalSignerDto>();

            if (CreateUpdateSignatureApproval.Departments.Any())
            {
                SelectedDepartments = Departments.Where(x => CreateUpdateSignatureApproval.Departments.Any(s => s.DepartmentId == x.Id || x.ChildDepartment.Any(c => c.Id == s.DepartmentId)));
            }

            if (CreateUpdateSignatureApproval.Signers.Any())
            {
                CreateUpdateSignatureApproval.Signers = CreateUpdateSignatureApproval.Signers.OrderBy(c => c.Index).ToList();

                var selectedUser = CreateUpdateSignatureApproval.Signers
                    .Where(x => !Users.Any(c => c.Id == x.UserId))
                    .Select(x => new UserDto()
                    {
                        Id = x.UserId,
                        FullName = x.Fullname
                    })
                    .ToList();
                if (selectedUser.Any())
                    SignerUsers.AddRange(selectedUser);
            }

            if (CreateUpdateSignatureApproval.Receivers.Any())
            {
                SelectedProcesserId = CreateUpdateSignatureApproval.Receivers.Where(x => x.Type == ReceiverType.Processer).Select(x => x.UserId).FirstOrDefault();
                SelectedNotificationUserIds = CreateUpdateSignatureApproval.Receivers.Where(x => x.Type == ReceiverType.NotificationRecipient).Select(x => x.UserId).ToList();

                var selectedUser = CreateUpdateSignatureApproval.Receivers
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

            StateHasChanged();
            CreateOrUpdateModal.Show();
        }

        public void HideCreateOrUpdateModal()
        {
            CreateOrUpdateModal.Hide();
        }

        public async Task OnSaveDraftSignatureApproval()
        {
            CreateUpdateSignatureApproval.Status = ApprovalStatus.Draft;
            await OnCreateUpdateSignatureApproval();
        }

        public async Task OnSaveSignatureApproval()
        {
            if (CreateUpdateSignatureApproval.Status == ApprovalStatus.Returned)
            {
                if (CreateUpdateSignatureApproval.Signers != null && CreateUpdateSignatureApproval.Signers.Any())
                {
                    CreateUpdateSignatureApproval.Signers = CreateUpdateSignatureApproval.Signers
                        .Select(x =>
                        {
                            x.Id = Guid.NewGuid();
                            x.IsAddNew = true;
                            x.Status = ApproverAction.None;
                            x.ApprovalDate = null;
                            x.Note = null;
                            x.CreatedDate = DateTime.Now;
                            return x;
                        })
                        .ToList();
                }
            }

            if (CreateUpdateSignatureApproval.Status == ApprovalStatus.Draft || CreateUpdateSignatureApproval.Status == ApprovalStatus.Returned)
                CreateUpdateSignatureApproval.Status = ApprovalStatus.Pending;
            await OnCreateUpdateSignatureApproval();
        }

        public async Task OnCreateUpdateSignatureApproval()
        {
            IsProcessing = true;
            var DepartmentIds = (SelectedDepartments.OfType<DepartmentDto>())
                        .Where(x => x.ChildDepartment.Count == 0)
                        .Select(x => x.Id).ToList();

            if (!DepartmentIds.Any())
            {
                NotifyMessage(NotificationSeverity.Error, L["DepartmentRequired"], 2000);
                IsProcessing = false;
                return;
            }

            if (string.IsNullOrEmpty(CreateUpdateSignatureApproval.Code))
            {
                NotifyMessage(NotificationSeverity.Error, L["CodeRequired"], 2000);
                IsProcessing = false;
                return;
            }

            if (string.IsNullOrEmpty(CreateUpdateSignatureApproval.Name))
            {
                NotifyMessage(NotificationSeverity.Error, L["NameRequired"], 2000);
                IsProcessing = false;
                return;
            }

            if (CreateUpdateSignatureApproval.UserId == null || CreateUpdateSignatureApproval.UserId == Guid.Empty)
            {
                NotifyMessage(NotificationSeverity.Error, L["SignerRequired"], 2000);
                IsProcessing = false;
                return;
            }

            if (CreateUpdateSignatureApproval.ApprovalDate == null)
            {
                NotifyMessage(NotificationSeverity.Error, L["ApprovalDateRequired"], 2000);
                IsProcessing = false;
                return;
            }

            if (CreateUpdateSignatureApproval.PreferredDate == null)
            {
                NotifyMessage(NotificationSeverity.Error, L["PreferredDateRequired"], 2000);
                IsProcessing = false;
                return;
            }

            if (!CreateUpdateSignatureApproval.Signers.Any() || CreateUpdateSignatureApproval.Signers.Any(c => c.UserId == Guid.Empty))
            {
                NotifyMessage(NotificationSeverity.Error, L["ApproverRequired"], 2000);
                IsProcessing = false;
                return;
            }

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
                            CreateUpdateSignatureApproval.AbsolutePath = fileDto.Path;
                            CreateUpdateSignatureApproval.FileName = fileDto.FileName;
                            CreateUpdateSignatureApproval.Extentions = fileDto.Extension;
                            CreateUpdateSignatureApproval.URL = fileDto.Url;

                        }
                    },
                    ActionType.UploadFile,
                    true
                );
            }

            if (UploadFiles != null)
            {
                CreateUpdateSignatureApproval.AttachFiles = CreateUpdateSignatureApproval.AttachFiles.Where(x => !string.IsNullOrEmpty(x.AbsolutePath)).ToList();
                await InvokeAsync(
                    async () =>
                    {
                        foreach (var file in UploadFiles)
                        {
                            if (file.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                                throw new FailedOperation(@L["FileSoBig"]);
                            var fileDto = await _uploadService.UploadDocumentFile(file);
                            if (fileDto != null)
                            {
                                CreateUpdateSignatureApproval.AttachFiles.Add(new SignatureApprovalAttachDto()
                                {
                                    ApprovalId = SelectedSignatureApprovalId ?? Guid.Empty,
                                    AbsolutePath = fileDto.Path,
                                    FileName = fileDto.FileName,
                                    Extentions = fileDto.Extension,
                                    URL = fileDto.Url
                                });
                            }
                        }
                    },
                    ActionType.UploadFile,
                    true
                );
            }

            await InvokeAsync(
                async () =>
                {
                    if (string.IsNullOrEmpty(CreateUpdateSignatureApproval.AbsolutePath))
                        throw new FailedOperation(L["SignTemplateNotFound"]);

                    CreateUpdateSignatureApproval.Receivers = new List<SignatureApprovalReceiverDto>();
                    if (SelectedProcesserId != Guid.Empty)
                        CreateUpdateSignatureApproval.Receivers.Add(new SignatureApprovalReceiverDto()
                        {
                            UserId = SelectedProcesserId,
                            Type = ReceiverType.Processer
                        });
                    if (SelectedNotificationUserIds.Any())
                        CreateUpdateSignatureApproval.Receivers.AddRange(
                            SelectedNotificationUserIds
                            .Select(userId => new SignatureApprovalReceiverDto()
                            {
                                UserId = userId,
                                Type = ReceiverType.NotificationRecipient
                            })
                        );

                    CreateUpdateSignatureApproval.Departments = DepartmentIds
                        .Select(c => new SignatureApprovalDepartmentDto()
                        {
                            DepartmentId = c,
                            ApprovalId = SelectedSignatureApprovalId ?? Guid.Empty,
                            Id = CreateUpdateSignatureApproval.Departments.FirstOrDefault(x => x.DepartmentId == c)?.Id ?? Guid.Empty
                        })
                        .ToList();

                    CreateUpdateSignatureApproval.Signers = CreateUpdateSignatureApproval.Signers
                        .Select(x =>
                        {
                            if (x.IsAddNew)
                                x.ApprovalDeadline = DateTime.Now.AddDays(x.ApprovalDay);
                            return x;
                        })
                        .ToList();

                    if (SelectedSignatureApprovalId.HasValue)
                    {
                        await _signatureService.UpdateAsync(CreateUpdateSignatureApproval, SelectedSignatureApprovalId.Value);
                    }
                    else
                    {
                        var result = await _signatureService.CreateAsync(CreateUpdateSignatureApproval);

                        if (result != null && CreateUpdateSignatureApproval.Status == ApprovalStatus.Pending)
                            SelectedSignatureApprovalId = result.Id;
                    }

                    HideCreateOrUpdateModal();
                    await GetSignatures();

                    if (SelectedSignatureApprovalId.HasValue && CreateUpdateSignatureApproval.Status == ApprovalStatus.Pending)
                        await _signatureService.CreatePdfFileAsync(SelectedSignatureApprovalId.Value, Guid.Empty);
                },
                SelectedSignatureApprovalId.HasValue ? ActionType.Update : ActionType.Create,
                true
            );
            IsProcessing = false;
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteSignatureApproval(id);
            }
        }

        public async Task DeleteSignatureApproval(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _signatureService.DeleteAsync(id);
                HideCreateOrUpdateModal();
                await GetSignatures();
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


        public async Task GetTemplates(LoadDataArgs? args)
        {
            SignTemplateFilter filter = new SignTemplateFilter()
            {
                Text = args?.Filter,
                DepartmentByUserId = CurUserId,
                Skip = 0,
                Take = 10
            };
            SignTemplates = await _signTemplateService.GetAllAsync(filter);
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

        async Task OnChangeFileAttachAtNewModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    var uploadFiles = e.GetMultipleFiles().ToList();

                    foreach (var file in uploadFiles)
                        if (file.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                            throw new FailedOperation(@L["FileSoBig"]);
                        else
                        {
                            if (UploadFiles == null)
                                UploadFiles = new List<IBrowserFile>();

                            UploadFiles.Add(file);
                            CreateUpdateSignatureApproval.AttachFiles.Add(new SignatureApprovalAttachDto()
                            {
                                FileName = file.Name,
                                Id = Guid.NewGuid()
                            });
                        }
                },
                ActionType.UploadFile
            );
        }

        async Task OnChangeSignTemplate(object value)
        {
            await InvokeAsync(
                async () =>
                {
                    if (SelectedSignTemplateId is not null)
                    {
                        var signTemplate = await _signTemplateService.GetByIdAsync(SelectedSignTemplateId.Value);

                        if (signTemplate is not null)
                        {
                            CreateUpdateSignatureApproval.Signers = new List<SignatureApprovalSignerDto>();
                            CreateUpdateSignatureApproval.Signers = signTemplate.Signers.Select((x, i) => new SignatureApprovalSignerDto()
                            {
                                Id = Guid.NewGuid(),
                                ApprovalDay = x.Deadline,
                                UserId = x.UserId,
                                Fullname = x.Fullname,
                                IsDigSign = x.IsDigital,
                                ApprovalDeadline = DateTime.Now.AddDays(x.Deadline),
                                Status = ApproverAction.None,
                                Index = i + 1,
                                IsAddNew = true
                            }).ToList();
                            CreateUpdateSignatureApproval.ApprovalProcess = signTemplate.ApprovalProcess;
                            CreateUpdateSignatureApproval.Desc = signTemplate.Note;
                            CreateUpdateSignatureApproval.FileName = signTemplate.FileName;
                            CreateUpdateSignatureApproval.Extentions = signTemplate.Extentions;
                            CreateUpdateSignatureApproval.AbsolutePath = signTemplate.AbsolutePath;
                            CreateUpdateSignatureApproval.URL = signTemplate.URL;
                            CreateUpdateSignatureApproval.SignGroupId = signTemplate.SignGroupId;
                            CreateUpdateSignatureApproval.IsEdit = signTemplate.IsEdit;
                        }
                    }
                },
                ActionType.Get
            );
        }

        void AddNewApprover()
        {
            CreateUpdateSignatureApproval.Signers.Add(new SignatureApprovalSignerDto()
            {
                Id = Guid.NewGuid(),
                IsAddNew = true,
                Index = CreateUpdateSignatureApproval.Signers.Any() ? CreateUpdateSignatureApproval.Signers.Max(x => x.Index) : 1
            });
        }

        void RemoveSigner(Guid id)
        {
            CreateUpdateSignatureApproval.Signers = CreateUpdateSignatureApproval.Signers.Where(x => x.Id != id).ToList();
        }

        void RemoveAttachFile(Guid id)
        {
            CreateUpdateSignatureApproval.AttachFiles = CreateUpdateSignatureApproval.AttachFiles.Where(x => x.Id != id).ToList();
        }

        public async Task GetUserByFilters(LoadDataArgs? args)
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
                FilterText = args?.Filter,
                CompanyId = CompanyId
            });

            if (result.IsSuccess)
            {
                Users = result.Data;
                StateHasChanged();
            }
        }
        public async Task GetUserSignByFilters(LoadDataArgs? args)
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
                FilterText = args?.Filter,
                CompanyId = CompanyId,
                IsRequiredSign = true
            });

            if (result.IsSuccess)
            {
                SignerUsers = result.Data;
                StateHasChanged();
            }
        }
    }
}