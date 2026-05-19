using System;
using System.Text.Json;
using Contract.Comments;
using Contract.DocumentFiles;
using Contract.Identity.UserManager;
using Contract.SigningFiles;
using Syncfusion.Blazor.DocumentEditor;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using Syncfusion.DocIO.DLS;
using System.IO;
using Contract.Uploads;
using WebClient.Helper;
using System.Reflection.Metadata;

namespace WebClient.Pages.Admin
{
    public partial class MyFileDetail
    {
        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public Guid SelectedUser1Id = Guid.Empty;
        public Guid SelectedUser2Id = Guid.Empty;

        public DocumentFileDto ViewDocumentFile { get; set; } = new DocumentFileDto();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<CommentWithNavPropertiesDto> CommentsDto =
            new List<CommentWithNavPropertiesDto>();

        public string SignY { set; get; }
        public string SignX { set; get; }
        public string SignY2 { set; get; }
        public string SignX2 { set; get; }
        public int? PageNumberSign2 { get; set; }
        public int? PageNumberSign1 { get; set; }

        public string HeaderTitle = "My File Detail";
        public bool IsLoading { get; set; } = true;
        public bool IsVisible { get; set; }
        public string UserName { set; get; }
        public Guid UserId { set; get; }

        [Parameter]
        public string? Id { get; set; }
        public Guid FileId { get; set; } = Guid.Empty;
        public List<SigningFileRequest> ListRequestSign = new List<SigningFileRequest>();
        public DocumentFileDto DocumentFileDto { get; set; } = new DocumentFileDto();
        public MyFileDetail() { }
        TabPosition tabPosition = TabPosition.Top;
        public string sfdtString { set; get; }

        public bool ReadOnly { get; set; }
        public bool ShowProperties { get; set; } = true;
        public SfDocumentEditorContainer container { get; set; } = default!;
        IEnumerable<bool> SignTypes;
        public string userSignImageUrl = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            IsLoading = true;
            if (!Guid.TryParse(Id, out Guid fileIdValue))
                fileIdValue = Guid.Empty;

            FileId = fileIdValue;
            var file = await _myFileService.GetAsync(FileId);
            DocumentFileDto = await _documentFileService.GetAsync(file.DocumentFileId);
            SignTypes = new List<bool> { false, true };
            IsLoading = false;
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(
                    async () =>
                    {
                        HeaderTitle = @L["MyFileDetail"];
                        UserName = await GetUserNameAsync();
                        UserId = await GetUserIdAsync();

                        await GetUsers();
                        await GetComments();

                        if (DocumentFileDto != null)
                        {
                            await JS.InvokeAsync<object>(
                                "webviewerFunctions.initWebViewer",
                                !string.IsNullOrEmpty(DocumentFileDto.SignURL) ? DocumentFileDto.SignURL : DocumentFileDto.PDFURL
                            );
                        }
                        StateHasChanged();
                    },
                    ActionType.LoadData,
                    false
                );
            }
        }

        public async Task GetProfile()
        {
            var userNav = await _userManagerService.GetWithNavigationProperties(
                UserId
            );
            if(userNav != null && userNav.User != null)
            {
                userSignImageUrl = userNav.User?.SignImgageUrl ?? string.Empty ;
            }
        }


        public async Task OnLoad(object args)
        {
            try
            {
                SfDocumentEditor editor = container.DocumentEditor;
                await editor.OpenAsync(sfdtString);
                //To observe the memory go down, null out the reference of sfdtString variable.
                sfdtString = null;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
        }


        void OnChange(int index)
        {
            Console.WriteLine($"Tab with index {index} was selected.");
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoNotPatientAsync();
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

        [JSInvokable]
        public async Task SetCoordinator(int pageNumber, float x, float y, int order)
        {
            var item = ListRequestSign.FirstOrDefault(x => x.Order == order);
            item.PageNumberSign = pageNumber;
            item.X = ((int)Math.Round(x));
            item.Y = ((int)Math.Round(y));
            item.XValue = item.X.ToString();
            item.YValue = item.Y.ToString();
            StateHasChanged();
        }

        async Task SendRequestSign()
        {
            IsLoading = true;
            
            if (
               !ListRequestSign.Any(x => Guid.Empty == x.ReceiverId)
            )
            {
                try
                {
                    var result = await InvokeAsync(
                        async () =>
                        {
                            var signFile =
                                await _signingFileService.SendNotificationForDepartmentUsersAndDefineUsers(
                                  ListRequestSign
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

        public async Task<bool> OnSaveDocument()
        {
            string fileName = DocumentFileDto.FileName;

            try
            {
                bool prepareFile = await MailMergeImage.Execute(
                    documentUrlFile: DocumentFileDto.URL.Replace("document-files//", "document-files/"),
                    userSignImgUrl: userSignImageUrl,
                    textToReplaceWithSignImg: "ELECTRONICSIGNATURE01", DocumentFileDto.Extentions);

                if (prepareFile)
                {
                    using (FileStream fileStreamPdf = new FileStream(Path.GetFullPath(@"wwwroot/Data/Result.docx"), FileMode.Open, FileAccess.ReadWrite))
                    {
                        using (Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(fileStreamPdf, Syncfusion.DocIO.FormatType.Docx))
                        {
                            using (DocIORenderer render = new DocIORenderer())
                            {
                                using (PdfDocument pdfDocument = render.ConvertToPDF(document))
                                {
                                    MemoryStream streamPdf = new MemoryStream();
                                    pdfDocument.Save(streamPdf);
                                    streamPdf.Position = 0;
                                    byte[] byteArrayPdf = streamPdf.ToArray();
                                    fileName = fileName.Replace(DocumentFileDto.Extentions, ".pdf");
                                    var fileDtoPdf = await _uploadService.UploadDocumentBytes(byteArrayPdf, fileName);
                                    if (fileDtoPdf != null)
                                    {
                                        await _documentFileService.UpdatePdfUrlAsync(DocumentFileDto.Id, fileDtoPdf.Url);
                                    }
                                    else return false;
                                }
                            }
                        }
                    }
                    File.Delete(Path.GetFullPath(@"wwwroot/Data/Result.docx"));
                }

                return false;
            }
            catch 
            {
                return false;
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
                            new UserSignRequest { UserId = UserId, FielId = FileId }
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
    }
}
