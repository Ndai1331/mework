using Blazorise;
using Contract.Appointments;
using Contract.Base;
using Contract.BloodPressures;
using Contract.Departments;
using Contract.Files;
using Contract.Identity.UserManager;
using Contract.ProjectTemplates;
using Contract.Services;
using Contract.Signs.SignatureApprovals;
using Contract.Signs.SignGroups;
using Contract.Signs.SignTemplates;
using Contract.Specialties;
using Contract.Statistics;
using Core.Enum;
using Core.Extension;
using Domain.Identity.Users;
using Domain.ProjectTemplates;
using Domain.Signs.SignGroups;
using FluentDateTime;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using PdfSharp.Pdf.Filters;
using Radzen;
using Radzen.Blazor;
using System.Security.Claims;
using WebClient;
using WebClient.Exceptions;
using WebClient.Pages;
using WebClient.Pages.Admin;
using WebClient.Pages.Admin.Signs;
using WebClient.Service.Signs.SignatureApprovals;
using WebClient.Setting;
using static MudBlazor.CategoryTypes;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace WebClient.Pages.Admin.Signs
{
    public partial class SignatureApproval
    {
        public string HeaderTitle;

        public int SelectedTabIndex = 0;
        public List<SignatureApprovalDto> SignatureApprovalList { get; set; } = new List<SignatureApprovalDto>();
        public int TotalItem { get; set; } = 0;
        public int DefaultPageSize { get; set; } = 10;
        SignatureApprovalFilter Filter = new SignatureApprovalFilter();

        public SignatureApprovalDto? SelectedSignature { get; set; } = new SignatureApprovalDto();
        public SignApprovalRequest ActionSignApproval { get; set; } = new SignApprovalRequest();
        public List<UserDto> Users { get; set; } = new List<UserDto>();
        public string ActionSignIcon { get; set; } = "save";
        public IList<SignatureApprovalDto> SelectedSignatures { get; set; } = new List<SignatureApprovalDto>();
        public IList<ApprovalDiscussionDto> Discussions { get; set; } = new List<ApprovalDiscussionDto>();

        public IList<SignatureApprovalSignerDto> SignerApprovalHistories { get; set; } = new List<SignatureApprovalSignerDto>();
        public bool IsLoading { get; set; } = true;
        public bool IsReadonly { get; set; } = false;
        public bool IsShowDetail { get; set; } = false;
        public bool IsShowSignaturePanel { get; set; } = false;
        public Modal SignatureApprovalModal;
        public Modal ApprovalModal;
        public Modal HistoryModal;
        public Modal PDFViewerModal;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string PDFUrl { get; set; }
        public string PDFHeaderTitle { get; set; }
        public string CommentInput { get; set; } = string.Empty;

        public Guid CurUserId { get; set; } = Guid.Empty;
        public int CompanyId { get; set; }

        public CreateUpdateSignatureApprovalDto CreateUpdateSignatureApproval { get; set; } = new CreateUpdateSignatureApprovalDto();
        public Guid? SelectedSignatureApprovalId { get; set; }

        public int? SelectedSignTemplateId { get; set; }

        public bool IsProcessing { get; set; } = false;
        public Modal CreateOrUpdateModal;
        public string CreateUpdateTitle { get; set; } = "Create Sign template";

        public int? SelectedSignGroupId { get; set; }

        public List<DepartmentDto> CloneDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> SelectionHierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> HierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> FilterDepartments { get; set; } = new List<DepartmentDto>();
        public Guid? SelectedFilterDepartmentId { get; set; }
        public List<SignTemplateDto> SignTemplates { get; set; } = new List<SignTemplateDto>();
        public List<DropDownListBase<ApprovalProcess>> ApprovalProcesses { get; set; } = new List<DropDownListBase<ApprovalProcess>>();
        public List<DropDownListBase<ApprovalStatus>> SignStatus { get; set; } = new List<DropDownListBase<ApprovalStatus>>();
        public List<UserDto> SignerUsers { get; set; } = new List<UserDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();

        public List<Guid> SelectedNotificationUserIds { get; set; } = new List<Guid>();
        public Guid SelectedProcesserId { get; set; } = Guid.Empty;

        public IBrowserFile? UploadFile { get; set; }
        public List<IBrowserFile>? UploadFiles { get; set; }
        public string CurUserFullName { get; set; } = string.Empty;

        public RadzenPager pager;

        private System.Timers.Timer timer;
        public TimeSpan RemainingPreferredTime { get; set; } = TimeSpan.Zero;
        public List<SignGroupDto> SignGroups { get; set; } = new List<SignGroupDto>();
        public Guid? SelectedSignGroupFilterId { get; set; }

        public string? DepartmentFilter { get; set; }

        public bool IsAllowPublishDocument { get; set; } = false;

        [Inject] IMessageService _messageService { get; set; }

        public SignatureApproval()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                var dadteNow = DateTime.Now;
                StartDate = new DateTime(dadteNow.Year, dadteNow.Month, 1);
                EndDate = new DateTime(dadteNow.Year, dadteNow.Month, new DateTime(dadteNow.Year, dadteNow.Month, 1).AddMonths(1).AddDays(-1).Day);

                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["SignatureApproval"];
                    IsLoading = false;

                    CompanyId = await GetCompanyIdAsync();
                    CurUserId = await GetUserIdAsync();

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

                    Filter.Skip = 0;
                    Filter.Take = DefaultPageSize;
                    Filter.IsExistByUserId = true;
                    Filter.UserId = CurUserId;

                    await GetSignatures();
                    await GetDepartments();
                    await GetTemplates(null);
                    await GetUserByFilters(null);
                    await GetUserSignByFilters(null);
                    await GetGroups(new LoadDataArgs());


                    var authState = await AuthState;
                    var user = authState.User;
                    IsAllowPublishDocument = user.IsInRole("ADMIN") || user.IsInRole("DOCUMENTMANAGER");

                    if (SignId != Guid.Empty)
                    {
                        ShowSignatureApprovalPanel(SignId);
                    }

                    StateHasChanged();
                }, ActionType.LoadData, false);

                timer = new System.Timers.Timer(1000); // Cập nhật mỗi 1 giây
                timer.Elapsed += async (sender, e) => await UpdateRemainingTime();
                timer.AutoReset = true; // Lặp lại timer
                timer.Start();
            }
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }


        async Task GetSignatures()
        {
            Filter.StartDay = StartDate;
            Filter.EndDay = EndDate;

            var result = await _signatureService.GetAllAsync(Filter);
            if (result.IsSuccess)
            {
                SignatureApprovalList = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            await InvokeAsync(async () =>
            {
                await GetFilterDepartments();
            }, ActionType.Get, false);

            StateHasChanged();
        }

        async Task GetFilterDepartments()
        {
            FilterDepartments = await _signatureService.GetDepartmentsAsync(Filter);
            StateHasChanged();
        }

        public async Task ShowSignatureApprovalPanel(Guid? approvalId = default)
        {
            RemainingPreferredTime = TimeSpan.Zero;
            SelectedSignature = new SignatureApprovalDto();
            try
            {
                ActionSignApproval = new SignApprovalRequest();
                ActionSignApproval.SignerId = CurUserId;

                if (approvalId.HasValue && approvalId != Guid.Empty)
                {
                    SelectedSignature = await _signatureService.GetByIdAsync(approvalId.Value);

                    IsShowDetail = true;
                    ActionSignApproval.Ids = new List<Guid> { approvalId.Value };

                    await InvokeAsync(async () =>
                    {
                        Discussions = await _approvalDiscussionService.GetListAsync(approvalId.Value);
                    }, ActionType.Get, false);

                    await InvokeAsync(async () =>
                    {
                        SignerApprovalHistories = await _signatureSignerService.GetListAsync(approvalId.Value);
                    }, ActionType.Get, false);
                }
                else
                {
                    IsShowDetail = false;
                    if (SelectedSignatures.Any())
                        ActionSignApproval.Ids = SelectedSignatures.Select(x => x.Id).ToList();
                }

                if (IsShowDetail)
                {
                    await InvokeAsync(async () =>
                    {
                        if (SelectedSignature.Signers != null)
                        {
                            var selectedSigner = SelectedSignature.Signers
                                .OrderBy(c => c.Index)
                                .ThenByDescending(c => c.CreatedDate)
                                .FirstOrDefault(c => c.UserId == CurUserId && !c.IsDeleted && c.Status == ApproverAction.None);
                            if (selectedSigner != null)
                            {
                                if (SelectedSignature.ApprovalProcess == ApprovalProcess.SequenceApprover)
                                {
                                    var indexSigner = selectedSigner.Index;
                                    var minIndex = SelectedSignature.Signers.Min(c => c.Index);
                                    if (indexSigner == minIndex)
                                        selectedSigner.IsAllowAction = true;
                                    else
                                    {
                                        SignatureApprovalSignerDto? signerNext;
                                        SignatureApprovalSignerDto? signerPrev;
                                        if (selectedSigner.Status == ApproverAction.Approve)
                                        {
                                            signerNext = SelectedSignature.Signers
                                                .OrderBy(c => c.Index)
                                                .ThenByDescending(c => c.CreatedDate)
                                                .FirstOrDefault(c => !c.IsDeleted && c.Index == indexSigner + 1);
                                            if (signerNext == null || signerNext.Status == ApproverAction.None)
                                                selectedSigner.IsAllowAction = true;
                                        }
                                        else
                                        {
                                            signerPrev = SelectedSignature.Signers
                                                .OrderBy(c => c.Index)
                                                .ThenByDescending(c => c.CreatedDate)
                                                .FirstOrDefault(c => !c.IsDeleted && c.Index == indexSigner - 1);
                                            if (signerPrev.Status == ApproverAction.Approve)
                                                selectedSigner.IsAllowAction = true;
                                        }

                                        signerPrev = SelectedSignature.Signers
                                                .OrderBy(c => c.Index)
                                                .ThenByDescending(c => c.CreatedDate)
                                                .FirstOrDefault(c => !c.IsDeleted && c.Index == indexSigner - 1);
                                        if (signerPrev.Status == ApproverAction.Approve && signerPrev.UserId == CurUserId)
                                            signerPrev.IsAllowAction = true;
                                    }
                                }
                                else
                                {
                                    selectedSigner.IsAllowAction = true;
                                }
                            }
                            else
                            {
                                selectedSigner = SelectedSignature.Signers
                                .OrderByDescending(c => c.Index)
                                .ThenBy(c => c.CreatedDate)
                                .FirstOrDefault(c => !c.IsDeleted && c.Status == ApproverAction.Approve);
                                if (selectedSigner != null && selectedSigner.UserId == CurUserId)
                                {
                                    selectedSigner.IsAllowAction = true;
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(SelectedSignature.URLPdf))
                        {
                            await _signatureService.CreatePdfFileAsync(approvalId.Value, Guid.Empty);
                            SelectedSignature = await _signatureService.GetByIdAsync(approvalId.Value);
                        }
                        StateHasChanged();
                    }, ActionType.Get, false);
                }
                IsShowSignaturePanel = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task ShowApprovalModal(ApproverAction action)
        {
            ActionSignApproval.Action = action;
            ActionSignApproval.RefSignerId = Guid.Empty;
            switch (action)
            {
                case ApproverAction.Approve:
                    ActionSignIcon = "check";
                    break;
                case ApproverAction.Reject:
                    ActionSignIcon = "close";
                    break;
                case ApproverAction.Returned:
                    ActionSignIcon = "undo";
                    break;
                case ApproverAction.Forward:
                    ActionSignIcon = "forward";
                    break;
                case ApproverAction.Authority:
                    ActionSignIcon = "swap_horiz";
                    break;
                case ApproverAction.Cancel:
                    ActionSignIcon = "no_accounts";
                    break;
                default:
                    ActionSignIcon = "save";
                    break;
            }

            ApprovalModal.Show();
        }

        public async Task HideSignatureApprovalPanel()
        {
            IsShowSignaturePanel = false;
            await GetSignatures();
        }

        public void HideSignatureApprovalModal()
        {
            SignatureApprovalModal.Hide();
        }

        public void HideApprovalModal()
        {
            ApprovalModal.Hide();
        }

        public void HideHistoryModal()
        {
            HistoryModal.Hide();
        }

        public async Task OnSignatureApproval()
        {
            await InvokeAsync(async () =>
            {
                await _signatureService.UpdateApprovalActionAsync(ActionSignApproval);

                ApprovalModal.Hide();
                await GetSignatures();

                if (SelectedSignature.Id != Guid.Empty)
                    await ShowSignatureApprovalPanel(SelectedSignature.Id);
            }, ActionType.Create, false);
        }

        public async Task OnSendComment()
        {
            if (SelectedSignature == null)
                NotifyMessage(NotificationSeverity.Error, L[$"DataNotFound"], 2000);

            await InvokeAsync(async () =>
            {
                string fullname = await GetFullnameUserAsync();
                Guid userId = await GetUserIdAsync();

                await _approvalDiscussionService.CreateAsync(new CreateUpdateApprovalDiscussionDto()
                {
                    ApprovalId = SelectedSignature.Id,
                    Comment = CommentInput,
                    CommentDate = DateTime.Now,
                    UserId = userId
                });

                CommentInput = string.Empty;
                Discussions = await _approvalDiscussionService.GetListAsync(SelectedSignature.Id);
            }, ActionType.Create, false);

        }

        async Task DownloadFile(SignatureApprovalAttachDto item)
        {
            PDFUrl = item.URL;
            PDFHeaderTitle = $"{L["Attached"].Value}: {item.FileName}";
            switch (Path.GetExtension(item.FileName))
            {
                case ".pdf":
                    PDFViewerModal.Show();
                    break;

                default:
                    await JS.InvokeVoidAsync("downloadDifferentDomain", item.URL, item.FileName);
                    break;
            }
        }

        public MudBlazor.Color SetColorByFileExtension(string ext)
        {
            switch (ext)
            {
                case ".pdf":
                    {
                        return MudBlazor.Color.Error;
                    }

                case ".xlsx":
                    {
                        return MudBlazor.Color.Success;
                    }
                case ".docx":
                    {
                        return MudBlazor.Color.Info;
                    }
                default:
                    {
                        return MudBlazor.Color.Default;
                    }
            }
        }

        public async Task SignatureFilterByStatus(int value = 0)
        {
            IsShowSignaturePanel = false;
            SelectedTabIndex = value;

            Filter.IsExistByUserId = default;
            Filter.SignerId = default;
            Filter.UserId = default;
            Filter.NotifierId = default;
            switch (value)
            {
                case 1:
                    Filter.SignerId = CurUserId;
                    break;
                case 2:
                    Filter.NotifierId = CurUserId;
                    break;
                case 3:
                    Filter.UserId = CurUserId;
                    break;
                default:
                    Filter.UserId = CurUserId;
                    Filter.IsExistByUserId = true;
                    break;
            }

            pager.GoToPage(0, true);
        }

        public async Task CustomFilterChanged(ChangeEventArgs args)
        {
            Filter.Name = args.Value.ToString()?.Trim();

            pager.GoToPage(0, true);
        }

        public async Task ApprovalStatusChanged(ChangeEventArgs args)
        {
            var status = args.Value.ToString()?.Trim();

            Filter.Status = default;

            if (Enum.TryParse<ApprovalStatus>(status, out var approvalStatus))
                Filter.Status = approvalStatus;

            pager.GoToPage(0, true);
        }

        public void SignaturePDFViewer()
        {
            PDFUrl = SelectedSignature.URLPdf;
            PDFHeaderTitle = L["SignatureApproval"];
            PDFViewerModal.Show();
        }

        public async Task StartDateChanged(DateTime? selectedDate)
        {
            if (!selectedDate.HasValue)
            {
                NotifyMessage(NotificationSeverity.Error, "Từ ngày là bắt buộc", 2000);
                return;
            }
            if (selectedDate > EndDate)
            {
                NotifyMessage(NotificationSeverity.Error, "Từ ngày phải nhỏ hơn đến ngày", 2000);
                return;
            }

            StartDate = selectedDate.Value;

            pager.GoToPage(0, true);
        }
        public async Task EndDateChanged(DateTime? selectedDate)
        {
            if (!selectedDate.HasValue)
            {
                NotifyMessage(NotificationSeverity.Error, "Đến ngày là bắt buộc", 2000);
                return;
            }
            if (selectedDate < StartDate)
            {
                NotifyMessage(NotificationSeverity.Error, "Đến ngày phải lớn hơn từ ngày", 2000);
                return;
            }

            EndDate = selectedDate.Value;

            pager.GoToPage(0, true);
        }
        public async Task SignatureFilterByDepartment(Guid id)
        {
            IsShowSignaturePanel = false;
            if (id == SelectedFilterDepartmentId)
                SelectedFilterDepartmentId = default;
            else
                SelectedFilterDepartmentId = id;

            Filter.DepartmentId = SelectedFilterDepartmentId;

            pager.GoToPage(0, true);
        }

        async Task PageChanged(PagerEventArgs args)
        {
            Filter.Skip = args.Skip;
            Filter.Take = args.Top;

            await GetSignatures();
        }

        public async Task ShowCreateOrUpdateModal(Guid? id = default, bool isReadonly = false)
        {
            await InvokeAsync(
                async () =>
                {
                    IsProcessing = false;
                    SelectedSignatureApprovalId = id;
                    IsReadonly = isReadonly;
                    UploadFile = default;
                    UploadFiles = default;
                    SelectedDepartments = new List<DepartmentDto>();
                    CreateUpdateTitle = $"{L["Create"]} {L["Signature"]}";
                    CreateUpdateSignatureApproval = new CreateUpdateSignatureApprovalDto();

                    CreateUpdateSignatureApproval.UserId = CurUserId;
                    //nếu tạo mới
                    if (!id.HasValue)
                    {
                        long ticks = DateTime.UtcNow.Ticks;
                        int last5 = (int)(ticks % 100_000);                    // lấy phần dư 5 chữ số
                        CreateUpdateSignatureApproval.Code = last5.ToString("D5"); // pad thêm số 0 nếu thiếu

                    }
                    if (!Users.Any(x => x.Id == CurUserId))
                    {
                        Users.Add(new UserDto()
                        {
                            Id = CurUserId,
                            FullName = CurUserFullName
                        });
                    }

                    if (!SignerUsers.Any(x => x.Id == CurUserId))
                    {
                        SignerUsers.Add(new UserDto()
                        {
                            Id = CurUserId,
                            FullName = CurUserFullName
                        });
                    }

                    SelectedProcesserId = CurUserId;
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

                        var signers = await _signatureSignerService.GetListAsync(id.Value);
                        CreateUpdateSignatureApproval.Signers = signers
                            .Where(c => c.IsBaseSigner)
                            .Select(c =>
                            {
                                c.IsDeleted = false;
                                return c;
                            })
                            .ToList();
                    }

                    CreateUpdateSignatureApproval.CreatedBy = CurUserId;
                    CreateUpdateSignatureApproval.ModifiedBy = CurUserId;

                    if (CreateUpdateSignatureApproval.Departments == null)
                        CreateUpdateSignatureApproval.Departments = new List<SignatureApprovalDepartmentDto>();

                    if (CreateUpdateSignatureApproval.Signers == null)
                        CreateUpdateSignatureApproval.Signers = new List<SignatureApprovalSignerDto>();

                    if (CreateUpdateSignatureApproval.Departments.Any())
                    {
                        SelectedDepartments = Departments.Where(x =>
                            CreateUpdateSignatureApproval.Departments.Any(s => s.DepartmentId == x.Id)
                            || (
                                x.ChildDepartment.Count() == CreateUpdateSignatureApproval.Departments.Count(c => c.DepartmentParentCode == x.Id)
                                && x.ChildDepartment.Count() > 0
                            )
                        );
                    }

                    if (CreateUpdateSignatureApproval.Signers.Any())
                    {
                        CreateUpdateSignatureApproval.Signers = CreateUpdateSignatureApproval.Signers
                            .DistinctBy(c => c.Index)
                            .OrderBy(c => c.Index).ToList();

                        var selectedUser = CreateUpdateSignatureApproval.Signers
                            .Where(x => !SignerUsers.Any(c => c.Id == x.UserId))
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

                    DepartmentFilter = default;
                    UpdateFilterDepartment();

                    StateHasChanged();
                    CreateOrUpdateModal.Show();
                },
                ActionType.Get
            );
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
            if (
                CreateUpdateSignatureApproval.Status == ApprovalStatus.Returned
                || CreateUpdateSignatureApproval.Status == ApprovalStatus.Draft
                && CreateUpdateSignatureApproval.Signers.Count != CreateUpdateSignatureApproval.Signers.Count(c => c.Status == ApproverAction.None)
            )
            {
                if (CreateUpdateSignatureApproval.Signers != null && CreateUpdateSignatureApproval.Signers.Any())
                {
                    CreateUpdateSignatureApproval.Signers = CreateUpdateSignatureApproval.Signers
                        .Select(x =>
                        {
                            x.Id = Guid.NewGuid();
                            x.IsAddNew = true;
                            x.IsBaseSigner = true;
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
                            if (file.Size <= 0)
                                throw new FailedOperation(@L["FileSoInvalid"]);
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

                    pager.GoToPage(0, true);

                    if (SelectedSignatureApprovalId.HasValue)
                    {
                        if (CreateUpdateSignatureApproval.Status == ApprovalStatus.Pending)
                            await _signatureService.CreatePdfFileAsync(SelectedSignatureApprovalId.Value, Guid.Empty);

                        if (IsShowSignaturePanel)
                            await ShowSignatureApprovalPanel(SelectedSignatureApprovalId.Value);
                    }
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

                if (pager.PageNumbersCount == pager.CurrentPage && (pager.PageNumbersCount - 1) * DefaultPageSize == (pager.Count - 1))
                    pager.GoToPage(0, true);
                else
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
                                IsAddNew = true,
                                IsBaseSigner = true
                            }).ToList();
                            CreateUpdateSignatureApproval.ApprovalProcess = signTemplate.ApprovalProcess;
                            CreateUpdateSignatureApproval.Desc = signTemplate.Note;
                            CreateUpdateSignatureApproval.FileName = signTemplate.FileName;
                            CreateUpdateSignatureApproval.Extentions = signTemplate.Extentions;
                            CreateUpdateSignatureApproval.AbsolutePath = signTemplate.AbsolutePath;
                            CreateUpdateSignatureApproval.URL = signTemplate.URL;
                            CreateUpdateSignatureApproval.SignGroupId = signTemplate.SignGroupId;
                            CreateUpdateSignatureApproval.IsEdit = signTemplate.IsEdit;

                            if (CreateUpdateSignatureApproval.Signers.Any())
                            {
                                var selectedUser = CreateUpdateSignatureApproval.Signers
                                    .Where(x => !SignerUsers.Any(c => c.Id == x.UserId))
                                    .Select(x => new UserDto()
                                    {
                                        Id = x.UserId,
                                        FullName = x.Fullname
                                    })
                                    .ToList();
                                if (selectedUser.Any())
                                    SignerUsers.AddRange(selectedUser);
                            }
                        }
                    }
                },
                ActionType.Get
            );
        }

        void ApprovalDateChanged(DateTime? dateTime)
        {
            CreateUpdateSignatureApproval.ApprovalDate = dateTime ?? DateTime.Now;
            CreateUpdateSignatureApproval.PreferredDate = CreateUpdateSignatureApproval.ApprovalDate.AddDays(2).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        }
        void AddNewApprover()
        {
            CreateUpdateSignatureApproval.Signers.Add(new SignatureApprovalSignerDto()
            {
                Id = Guid.NewGuid(),
                IsAddNew = true,
                IsBaseSigner = true,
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
        public async Task GetUserSignByFilters(string? filter, bool isRequiredSignImageOny = false)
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
                CompanyId = CompanyId,
                IsRequiredSign = true,
                IsRequiredSignImageOnly = isRequiredSignImageOny
            });

            if (result.IsSuccess)
            {
                SignerUsers = result.Data;
                StateHasChanged();
            }
        }

        string RemainingTimeTextColor(TimeSpan? timeSpan)
        {
            if (!timeSpan.HasValue)
                return string.Empty;

            string textColor = " text-success";

            if (timeSpan.Value.TotalHours < 24)
                textColor = " text-warning";
            if (timeSpan.Value.TotalHours < 6)
                textColor = " text-danger";

            return textColor;
        }

        async Task UpdateRemainingTime()
        {
            if (
                SelectedSignature != null
                && SelectedSignature.Signers != null
                && SelectedSignature.Signers.Any(c => c.Status == ApproverAction.None)
            )
            {
                // Tính toán thời gian còn lại
                var now = DateTime.Now;
                var preferredDate = SelectedSignature.Signers.FirstOrDefault(c => c.Status == ApproverAction.None).ApprovalDeadline;
                RemainingPreferredTime = preferredDate - now;

                // Gọi StateHasChanged trên luồng chính (UI thread)
                await InvokeAsync(StateHasChanged);
            }
        }

        public async Task GetGroups(LoadDataArgs args)
        {
            SignGroups = await _signGroupService.GetAllAsync();
            if (!string.IsNullOrEmpty(args.Filter))
                SignGroups = SignGroups.Where(c => c.Name.ToLower().Contains(args.Filter)).ToList();
            StateHasChanged();
        }

        async Task SelectedSignGroupFilterChange(object id)
        {
            Filter.SignGroupId = (int?)id;
            await GetSignatures();
        }

        void DepartmentFilterChanged(object value)
        {
            DepartmentFilter = value?.ToString();
            UpdateFilterDepartment();
        }

        async Task ExportExcel()
        {
            await InvokeAsync(
                async () =>
                {
                    var result = await _signatureService.ExportExcel(Filter);

                    if (result.IsSuccess)
                    {
                        var fileName = $"signature_{DateTime.Now.ToString("yyyy_MM_dd")}.xlsx";

                        await JS.InvokeVoidAsync("saveAsFile", fileName, Convert.ToBase64String(result.Data));
                    }
                    else
                        NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
                },
                ActionType.Get,
                true
            );
        }
    }
}