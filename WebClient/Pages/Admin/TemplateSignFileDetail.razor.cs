using Blazorise;
using Contract.Identity.UserManager;
using Contract.TemplateSignFiles;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class TemplateSignFileDetail
    {
        public TemplateSignFileRequest CreateOrUpdateTemplateSignFileReq { get; set; } =
            new TemplateSignFileRequest();
        public TemplateSignFilePagingDto Filter { get; set; } = new TemplateSignFilePagingDto();

        [Inject]
        IMessageService _messageService { get; set; }
        public Modal CreateUpdateModal;
        public string HeaderTitle { get; set; } = "";
        public bool IsLoading { get; set; } = true;
        public IEnumerable<UserIdentityDto> Users { get; set; } = new List<UserIdentityDto>();
        public Guid UserId { set; get; }

        [Parameter]
        public string? Id { get; set; }
        public IBrowserFile? NewFile { get; set; }

        public TemplateSignFileDetail() { }

        protected override async Task OnInitializedAsync()
        {
            Guid id = Guid.Parse(Id);
            if (id != Guid.Empty)
            {
                var result = await _templateSignFileService.GetById(id);
                if (result.IsSuccess)
                {
                    CreateOrUpdateTemplateSignFileReq = ObjectMapper.Map<
                        TemplateSignFileWithNavigationPropertiesDto,
                        TemplateSignFileRequest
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
                        HeaderTitle = L["TemplateSignFileDetail"];
                        await GetUsers();

                        if (CreateOrUpdateTemplateSignFileReq != null &&
                        !string.IsNullOrEmpty(CreateOrUpdateTemplateSignFileReq.UrlFile))
                        {
                            await JS.InvokeAsync<object>(
                          "webviewerFunctions.initWebViewer",
                          CreateOrUpdateTemplateSignFileReq.UrlFile);
                        }

                        UserId = await GetUserIdAsync();
                        IsLoading = false;
                        StateHasChanged();
                    },
                    ActionType.LoadData,
                    false
                );
            }
        }

        async Task OnChangeFileAtNewModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {

                    if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                        throw new FailedOperation(@L["FileSoBig"]);

                    if (e.File.ContentType.Contains("pdf"))
                    {
                        var fileDto = await _uploadService.UploadDocumentFile(e.File);
                        await JS.InvokeAsync<object>(
                            "webviewerFunctions.initWebViewer",
                            fileDto.Url,
                            DotNetObjectReference.Create(this)
                        );

                        CreateOrUpdateTemplateSignFileReq.UrlFile = fileDto.Url;
                    }
                    else
                    {
                        NotifyMessage(
                   NotificationSeverity.Error,
                   L["OnlyPDFFile"],
                   2000
               );
                    }
                },
                ActionType.UploadFile
            );
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoNotPatientAsync();
        }

        async Task GetCoordinatorSign(int number)
        {
            await JS.InvokeVoidAsync("webviewerFunctions.allowSign", number);
        }

        [JSInvokable]
        public async Task SetCoordinator(int pageNumber, float x, float y, int order)
        {
            var item = CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.FirstOrDefault(x =>
                x.Order == order
            );
            item.X = ((int)Math.Round(x));
            item.Y = ((int)Math.Round(y));
            item.XValue = item.X.ToString();
            item.YValue = item.Y.ToString();
            item.PageNumberSign = pageNumber;
            StateHasChanged();
        }

        public async Task CreateOrUpdate()
        {
            IsLoading = true;

            if (
                CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.Count == 0
                || CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.Any(x =>
                    Guid.Empty == x.SignUserId
                )
            )
            {
                NotifyMessage(
                    NotificationSeverity.Error,
                    "Vui lòng chọn người ký và nhập đầy đủ thông tin",
                    2000
                );
            }
            else
            {
                if (
                    CreateOrUpdateTemplateSignFileReq.Id.HasValue
                    && CreateOrUpdateTemplateSignFileReq.Id.Value != Guid.Empty
                )
                {
                    await InvokeAsync(
                        async () =>
                        {
                            var result = await _templateSignFileService.UpdateAsync(
                                CreateOrUpdateTemplateSignFileReq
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
                            CreateOrUpdateTemplateSignFileReq.CreateBy = UserId;
                            var result = await _templateSignFileService.CreateAsync(
                                CreateOrUpdateTemplateSignFileReq
                            );
                        },
                        ActionType.Create,
                        true
                    );
                }
                BackToView();
            }
            IsLoading = false;
        }

        public async Task Delete(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(
                async () =>
                {
                    await _templateSignFileService.DeleteAsync(id);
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

        void AddMorePersonToSign()
        {
            var item = CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.LastOrDefault();
            CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.Add(
                new Contract.UserTemplateSignFiles.UserTemplateSignFileDto()
                {
                    X = 0,
                    Y = 0,
                    PageNumberSign = 1,
                    Order = item != null ? item.Order + 1 : 1,
                }
            );
        }

        public async Task RemovePersonToSign(int order)
        {
            var itemRemove = CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.FirstOrDefault(
                x => x.Order == order
            );
            if (itemRemove != null)
                CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.Remove(itemRemove);

            //cap nhat lai order
            int reOrder = 1;
            foreach (
                var item in CreateOrUpdateTemplateSignFileReq.UserTemplateSignFiles.OrderBy(x =>
                    x.Order
                )
            )
            {
                item.Order = reOrder++;
            }
        }

        void BackToView()
        {
            _navigationManager.NavigateTo($"/my-template-sign-file");
        }
    }
}
