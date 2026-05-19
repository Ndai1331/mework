using Contract.Comments;
using Contract.DocumentFiles;
using Contract.Identity.UserManager;
using Contract.SigningFiles;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;

namespace WebClient.Pages.Admin
{
    public partial class DocumentFileDetail
    {
        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public Guid SelectedUser1Id = Guid.Empty;
        public Guid SelectedUser2Id = Guid.Empty;

        public DocumentFileDto ViewDocumentFile { get; set; } = new DocumentFileDto();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<CommentWithNavPropertiesDto> CommentsDto =
            new List<CommentWithNavPropertiesDto>();

        public string SignComment { set; get; } = string.Empty;

        public string SignY { set; get; }
        public string SignX { set; get; }
        public string SignY2 { set; get; }
        public string SignX2 { set; get; }
        public int? PageNumberSign2 { get; set; }
        public int? PageNumberSign1 { get; set; }

        public string HeaderTitle = "Document File Detail";
        public bool IsLoading { get; set; } = true;
        public bool IsVisible { get; set; }
        public string UserName { set; get; }
        public Guid UserId { set; get; }

        [Parameter]
        public string? Id { get; set; }
        public Guid FileId { get; set; } = Guid.Empty;


        public List<SigningFileRequest> ListRequestSign = new List<SigningFileRequest>();
        public DocumentFileDto DocumentFileDto { get; set; } = new DocumentFileDto();



        public DocumentFileDetail() { }

        protected override async Task OnInitializedAsync()
        {
            IsLoading = true;
            if (!Guid.TryParse(Id, out Guid fileIdValue))
                fileIdValue = Guid.Empty;

            FileId = fileIdValue;
            DocumentFileDto = await _documentFileService.GetAsync(FileId);
            IsLoading = false;
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(
                    async () =>
                    {
                        HeaderTitle = @L["DocumentFileDetail"];
                        UserName = await GetUserNameAsync();
                        UserId = await GetUserIdAsync();
                        await GetUsers();
                        await GetComments();
                        await JS.InvokeAsync<object>(
                            "webviewerFunctions.initWebViewer",
                            !string.IsNullOrEmpty(DocumentFileDto.SignURL) ? DocumentFileDto.SignURL : DocumentFileDto.PDFURL,
                            DotNetObjectReference.Create(this)
                        );

                        StateHasChanged();
                    },
                    ActionType.LoadData,
                    false
                );
            }
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoAsync();
        }
        async Task GetComments()
        {
            CommentsDto = await _commentService.GetListWithNavProperties(new CommentFilter() { DestinationId = DocumentFileDto.Id });
        }
        async Task SendComment()
        {
            if (!NewComment.Content.IsNullOrWhiteSpace())
            {
                await InvokeAsync(
                    async () =>
                    {
                        NewComment.ContentType = CommentContentType.Note;
                        NewComment.CreatedBy = UserId;
                        NewComment.DestinationId = DocumentFileDto.Id;
                        NewComment.CreationDate = DateTime.Now;
                        NewComment.CommentType = CommentType.File;

                        var comment = await _commentService.CreateAsync(NewComment);
                        NewComment.Content = "";
                        CommentsDto.AddFirst(
                            new CommentWithNavPropertiesDto()
                            {
                                User = new UserIdentityDto()
                                {
                                    FullName = "You commented",
                                    Id = UserId
                                },
                                Comment = comment
                            }
                        );
                    },
                    ActionType.Create
                );
            }
        }

        async Task ViewDownloadFile(string url, Guid documentFileId)
        {
            ViewDocumentFile.DownloadCount += 1;
            await JS.InvokeVoidAsync("downloadURI", url, DateTime.Now.Date.ToString());
            await _documentFileService.UpdateDownloadCountAsync(documentFileId);
            StateHasChanged();
        }

        async Task PrintFile(Guid documentFileId)
        {
            ViewDocumentFile.PrintCount += 1;
            await _documentFileService.UpdatePrintCountAsync(documentFileId);
            await JS.InvokeVoidAsync("printAsFile", "bv-199");
        }

        async Task GetCoordinatorSign(int number)
        {
            await JS.InvokeVoidAsync("webviewerFunctions.allowSign", number);
        }


        async Task ViewSignedFile(Guid signedFileId)
        {

            try
            {
                var result = await _signingFileService.GetUrl(signedFileId);
                if (result.IsSuccess)
                {
                    await JS.InvokeAsync<object>("open", result.Data, "_blank");
                }
                else
                {
                    NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
                }
            }
            catch (Exception ex)
            {
                NotifyMessage(NotificationSeverity.Error, ex.Message, 2000);
            }
        }


        async Task SendRequestSign()
        {
            IsLoading = true;

            if (
                ListRequestSign != null && ListRequestSign.Count > 0
            )
            {
                try
                {
                    var result = await InvokeAsync(
                        async () =>
                        {
                            var signFile =
                                await _signingFileService.SendNotificationForDepartmentUsersAndDefineUsers(
                                  new List<SigningFileRequest>()
                                );
                        },
                        ActionType.Create
                    );
                    IsLoading = false;

                    NotifyMessage(NotificationSeverity.Success, "Gửi ký thành công", 2000);
                }
                catch (Exception ex)
                {
                    NotifyMessage(NotificationSeverity.Error, ex.Message, 2000);
                    IsLoading = false;
                }
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, "Vui lòng nhập đầy đủ thông tin", 2000);
                IsLoading = false;
            }
        }

        async Task Sign()
        {
            try
            {
                IsLoading = true;

                var result = await InvokeAsync(
                    async () =>
                    {
                        var signFile = await _signingFileService.Sign(
                            new UserSignRequest { Comment = SignComment, UserId = UserId, FielId = FileId, Order = DocumentFileDto.OrderSign }
                        );

                        if (signFile.IsSuccess)
                        {
                            NotifyMessage(NotificationSeverity.Success, "Ký thành công", 2000);
                            IsLoading = false;
                        }
                        else
                        {
                            NotifyMessage(NotificationSeverity.Error, signFile.Message, 2000);
                            IsLoading = false;
                        }
                    },
                    ActionType.Create
                );
            }
            catch (Exception ex)
            {
                NotifyMessage(NotificationSeverity.Error, ex.Message, 2000);
                IsLoading = false;
            }

            SignComment = string.Empty;
        }



        void AddMorePersonToSign()
        {
            ListRequestSign.Add(new SigningFileRequest()
            {
                FileId = DocumentFileDto.Id,
                Sender = UserId,
                ReceiverId = Guid.Empty,
                SentDate = DateTime.Now,
                Order = ListRequestSign.LastOrDefault() != null ? ListRequestSign.LastOrDefault().Order + 1 : 1,
            });
        }

        async Task RemovePersonToSign(int order)
        {
            var itemRemove = ListRequestSign.FirstOrDefault(x => x.Order == order);
            if (itemRemove != null)
                ListRequestSign.Remove(itemRemove);

            //cap nhat lai order
            int reOrder = 1;
            foreach (var item in ListRequestSign.OrderBy(x => x.Order))
            {
                item.Order = reOrder++;
            }
        }


    }
}
