using System.Text.Json;
using BlazorDateRangePicker;
using Blazorise;
using Contract.Base;
using Contract.Comments;
using Contract.Departments;
using Contract.DocumentFiles;
using Contract.DocumentTypes;
using Contract.FileFolders;
using Contract.Files;
using Contract.Identity.UserManager;
using Contract.IssuingAgencys;
using Contract.MyFiles;
using Contract.SendingFiles;
using Contract.TemplateSignFiles;
using Core.Enum;
using Core.Extension;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using Syncfusion.Blazor.DocumentEditor;
using WebClient.Components;
using WebClient.Exceptions;
using WebClient.Setting;

using System.IO;
using System.Net;
using Syncfusion.DocIO.DLS;
using Contract.Uploads;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;
using WebClient.Helper;
using Domain.Identity.Users;

namespace WebClient.Pages.Admin
{
    public partial class MyFile
    {
        public List<MyFileWithNavPropertiesDto> MyFileWithNavProperties { get; set; } =
            new List<MyFileWithNavPropertiesDto>();
        public List<TemplateSignFileDto> TemplateSignFiles { get; set; } =
            new List<TemplateSignFileDto>();

        public List<DocumentTypeDto> FileTypes { get; set; } = new List<DocumentTypeDto>();
        public List<DocumentTypeDto> HierarchicalFileTypes { get; set; } =
            new List<DocumentTypeDto>();

        public List<IssuingAgencyDto> IssuingAgencies { get; set; } = new List<IssuingAgencyDto>();
        public List<IssuingAgencyDto> HierarchicalIssuingAgencies { get; set; } =
            new List<IssuingAgencyDto>();
        public DocumentFileDto ViewDocumentFile { get; set; } = new DocumentFileDto();

        public List<FileFolderDto> FolderTree { get; set; } = new List<FileFolderDto>();
        public List<FileFolderDto> HierarchicalFileFolders { get; set; } =
            new List<FileFolderDto>();

        public IEnumerable<DepartmentDto> HierarchicalDepartments { get; set; } =
            new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();

        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public List<Guid> SelectedUserIds = new List<Guid>();

        public CreateUpdateMyFileDto NewMyFile { get; set; } = new CreateUpdateMyFileDto();
        public CreateUpdateMyFileDto EditingMyFile { get; set; } = new CreateUpdateMyFileDto();
        public SelectedDeletionRequestDto DeletionRequestDto = new SelectedDeletionRequestDto();
        public MyFileDto ViewMyFile { get; set; } = new MyFileDto();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<CommentWithNavPropertiesDto> CommentsDto =
            new List<CommentWithNavPropertiesDto>();

        public MyFileDto MyFileDto { get; set; } = new MyFileDto();
        public FileFolderDto SelectedFolder { get; set; } = new FileFolderDto();
        public List<FileFolderDto> Folders { get; set; } = new List<FileFolderDto>();
        public Dictionary<string, DateRange> DateRanges { get; set; } =
            new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);

        [Inject]
        IMessageService _messageService { get; set; }

        public MyFileFilter Filter { get; set; } = new MyFileFilter();

        public Modal CreateModal;
        public Modal EditingModal;
        public RZModel DeletionModal;

        public RZModel ViewModal;
        public RZModel SendingFileModel;

        public string HeaderTitle = "My Files";

        public IBrowserFile? NewFile { get; set; }
        public IBrowserFile? PdfFile { get; set; }
        public bool IsLoading { get; set; } = true;
        public bool IsVisible { get; set; }
        public bool IsAdmin { get; set; }
        public string UserName { set; get; }
        public string sfdtString { set; get; }


        public bool ReadOnly { get; set; }
        public bool ShowProperties { get; set; } = true;
        public SfDocumentEditorContainer container;

        public string userSignImageUrl = string.Empty;


        DocumentEditorSettingsModel settings = new DocumentEditorSettingsModel() { ShowRuler = true };

        public List<DropDownListBoolBase> SentSignDataFilters = new List<DropDownListBoolBase>()
        {
            new DropDownListBoolBase() { Text = "Đã trình ký", Value = true, },
            new DropDownListBoolBase() { Text = "Chưa trình ký", Value = false, }
        };

        public List<DropDownListBoolBase> ReceiverSignDataFilters = new List<DropDownListBoolBase>()
        {
            new DropDownListBoolBase() { Text = "Đã ký", Value = true, },
            new DropDownListBoolBase() { Text = "Chưa ký", Value = false, }
        };

        public MyFile() { }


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

        public void OnDocumentChange()
        {
            string name = container.DocumentEditor.DocumentName;
            if (name != "")
            {
            }
        }


        public async Task GetProfile()
        {
            var userNav = await _userManagerService.GetWithNavigationProperties(
                await GetUserIdAsync()
            );
            if (userNav != null && userNav.User != null)
            {
                userSignImageUrl = userNav.User?.SignImgageUrl ?? string.Empty;
            }
        }


        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(
                    async () =>
                    {
                        var roles = await GetUserRolesAsync();
                        if (roles.Contains("ADMIN"))
                        {
                            IsAdmin = true;
                        }
                        HeaderTitle = @L["MyFile"];
                        UserName = await GetUserNameAsync();
                        await InitTime();
                        await GetMyFiles();
                        await GetFileTypes();
                        await GetIssuingAgencies();
                        await GetFileFolders();
                        await GetDepartments();
                        await GetUsers();
                        await GetTemplates();
                        await GetProfile();
                        StateHasChanged();
                    },
                    ActionType.LoadData,
                    false
                );
            }
        }

        public async Task InitTime()
        {
            (DateRanges, Timeline.StartDay, Timeline.EndDay) =
                await GetDateRangePickersWithDefault();
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
        }

        public async Task GetTemplates()
        {
            var result = await _templateSignFileService.GetListAsync(
                new TemplateSignFilePagingDto() { Take = 0 }
            );
            if (result.IsSuccess)
            {
                TemplateSignFiles = result.Data;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }
        }

        public async Task GetMyFiles()
        {
            IsLoading = true;
            MyFileWithNavProperties = await _myFileService.GetListWithNavPropertiesAsync(Filter);
            IsLoading = false;
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoNotPatientAsync();
        }

        public async Task GetFileTypes()
        {
            FileTypes = await _documentTypeService.GetListAsync();

            var roots = FileTypes.Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfTypes(item, 0, HierarchicalFileTypes);
            }
        }

        public async Task GetIssuingAgencies()
        {
            IssuingAgencies = await _issuingAgencyService.GetListAsync();
            var roots = IssuingAgencies.Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfAgencies(item, 0, HierarchicalIssuingAgencies);
            }
        }

        public async Task GetDepartments()
        {
            Departments = await _departmentService.GetListAsync();
            HierarchicalDepartments = Departments;
            foreach (var item in HierarchicalDepartments)
            {
                var childDepartments = HierarchicalDepartments
                    .Where(x => x.ParentCode == item.Id)
                    .ToList();
                item.ChildDepartment = childDepartments;
            }

            HierarchicalDepartments = HierarchicalDepartments.Where(x => x.ParentCode == null);
        }

        public async Task GetFileFolders()
        {
            Folders = await _fileFolderService.GetListAsync();

            foreach (var item in Folders)
            {
                var childFolders = Folders.Where(x => x.ParentCode == item.Id).ToList();
                item.ChildFolders = childFolders;
            }

            FolderTree = Folders.Where(x => x.ParentCode == null).ToList();

            var folders = Folders.CloneList();

            var roots = folders.Where(x => x.ParentCode == null).ToList().CloneList();

            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfFolder(item, folders, 0, HierarchicalFileFolders);
            }
        }

        public void TransformHierarchicalTreeOfFolder(
            FileFolderDto root,
            List<FileFolderDto> folders,
            int level,
            List<FileFolderDto> hierarchicalFolders
        )
        {
            var icon = SetSpaceByLevel(level);
            root.Name = icon + root.Name;
            hierarchicalFolders.Add(root);
            var childNode = folders.Where(x => x.ParentCode == root.Id);

            foreach (var item in childNode)
            {
                TransformHierarchicalTreeOfFolder(item, folders, level + 1, hierarchicalFolders);
            }
        }

        public void TransformHierarchicalTreeOfAgencies(
            IssuingAgencyDto root,
            int level,
            List<IssuingAgencyDto> hierarchicalIssuingAgencies
        )
        {
            var icon = SetSpaceByLevel(level);
            root.Name = icon + root.Name;
            hierarchicalIssuingAgencies.Add(root);
            var childNode = IssuingAgencies.Where(x => x.ParentCode == root.Id);

            foreach (var item in childNode)
            {
                TransformHierarchicalTreeOfAgencies(item, level + 1, hierarchicalIssuingAgencies);
            }
        }

        public void TransformHierarchicalTreeOfTypes(
            DocumentTypeDto root,
            int level,
            List<DocumentTypeDto> hierarchicalTypes
        )
        {
            var icon = SetSpaceByLevel(level);
            root.Name = icon + root.Name;
            hierarchicalTypes.Add(root);
            var childNode = FileTypes.Where(x => x.ParentCode == root.Id);

            foreach (var item in childNode)
            {
                TransformHierarchicalTreeOfTypes(item, level + 1, hierarchicalTypes);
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

        public byte[] FileBytes { get; set; }

        async Task OnChangeFileAtNewModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    NewFile = null;
                    NewFile = e.File;

                    if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                        throw new FailedOperation(@L["FileSoBig"]);

                    //if (NewFile.ContentType.Contains("pdf"))
                    //{
                    PdfFile = NewFile;

                    var fileDto = await _uploadService.UploadDocumentFile(PdfFile);

                    NewMyFile.AbsolutePath = fileDto.Path;
                    NewMyFile.FileName = fileDto.FileName;
                    NewMyFile.Extentions = fileDto.Extension;
                    NewMyFile.URL = fileDto.Url;
                    NewMyFile.CreatedByUserName = UserName;

                    if (fileDto != null)
                    {
                        try
                        {
                            System.Net.WebClient webClient = new System.Net.WebClient();
                            string fileUrl = fileDto.Url.Replace("document-files//", "document-files/");
                            byte[] byteArray = webClient.DownloadData(fileUrl);
                            Stream stream = new MemoryStream(byteArray);

                            string urlPDF = await ConverToPdfFile(fileDto.FileName, fileUrl, fileDto.Extension);
                            if (!string.IsNullOrEmpty(urlPDF))
                            {
                                NewMyFile.PDFURL = urlPDF;
                                await JS.InvokeAsync<object>(
                                    "webviewerFunctions.initWebViewer",
                                    urlPDF
                                );
                            }
                            else
                            {
                                NotifyMessage(NotificationSeverity.Error, $"Không thể chuyển đổi file sang pdf", 2000);
                            }
                        }
                        catch (Exception ex)
                        {
                            NotifyMessage(NotificationSeverity.Error, ex.Message.Contains("complex") ? "File có chứa hình ảnh không thể chuyển đổi" : $"Không thể chuyển đổi file sang pdf", 2000);
                        }
                    }
                },
                ActionType.UploadFile
            );
        }

        public async Task<string> ConverToPdfFile(string fileName, string documentUrlFile, string documentFileExtesion)
        {
            string urlFile = string.Empty;
            try
            {
                bool prepareFile = await MailMergeImage.Execute(
                    documentUrlFile: documentUrlFile,
                    userSignImgUrl: userSignImageUrl,
                    textToReplaceWithSignImg: "ELECTRONICSIGNATURE01"
                    , documentFileExtesion);

                if (prepareFile)
                {
                    using (FileStream fileStreamPdf = new FileStream(Path.GetFullPath($"wwwroot/Data/Result{documentFileExtesion}"), FileMode.Open, FileAccess.ReadWrite))
                    {
                        using (Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(fileStreamPdf, documentFileExtesion == ".docx" ? Syncfusion.DocIO.FormatType.Docx : Syncfusion.DocIO.FormatType.Doc))
                        {
                            using (DocIORenderer render = new DocIORenderer())
                            {
                                using (PdfDocument pdfDocument = render.ConvertToPDF(document))
                                {
                                    MemoryStream streamPdf = new MemoryStream();
                                    pdfDocument.Save(streamPdf);
                                    streamPdf.Position = 0;
                                    byte[] byteArrayPdf = streamPdf.ToArray();
                                    fileName = fileName.Replace(documentFileExtesion, ".pdf");
                                    var fileDtoPdf = await _uploadService.UploadDocumentBytes(byteArrayPdf, fileName);
                                    if (fileDtoPdf != null)
                                    {
                                        urlFile = fileDtoPdf.Url;
                                    }

                                }
                            }
                        }
                    }
                    File.Delete(Path.GetFullPath(@"wwwroot/Data/Result.docx"));
                }

                return urlFile;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }


        public async Task CreateMyFile()
        {
            await InvokeAsync(
                async () =>
                {
                    if (NewFile is null)
                    {
                        throw new FailedOperation(L["NotAnyImportFile"]);
                    }

                    NewMyFile.CreatedByUserName = UserName;
                    if (NewMyFile != null && NewMyFile.URL != string.Empty)
                    {
                        await _myFileService.CreateAsync(input: NewMyFile);
                    }
                    HideNewModal();
                    await GetMyFiles();
                },
                ActionType.Create,
                true
            );
        }

        public void ShowNewModal()
        {
            NewMyFile = new CreateUpdateMyFileDto();
            NewFile = null;
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }

        public async void ShowDeletionModal(Guid id)
        {
            DeletionRequestDto = new SelectedDeletionRequestDto();
            DeletionRequestDto.FileId = id;
            await DeletionModal.ShowModel();
        }

        public async Task DeleteMyFile()
        {
            await InvokeAsync(
                async () =>
                {
                    await _myFileService.DeleteByOptionsAsync(DeletionRequestDto);
                    HideDeletionModal();
                    await GetMyFiles();
                },
                ActionType.Delete,
                true
            );
        }

        public async Task DeleteDocumentFile()
        {
            await InvokeAsync(
                async () =>
                {
                    await _myFileService.DeleteByOptionsAsync(DeletionRequestDto);
                    HideDeletionModal();
                    await GetMyFiles();
                },
                ActionType.Delete,
                true
            );
        }

        public void HideDeletionModal()
        {
            DeletionModal.HideModel();
        }

        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
            await GetMyFiles();
        }

        public async Task OnChangeSelectedAgency(object value)
        {
            await GetMyFiles();
        }

        public async Task OnChangeSelectedType(object value)
        {
            await GetMyFiles();
        }

        async Task OnChangeSelectedFolder(TreeEventArgs args)
        {
            SelectedFolder = (FileFolderDto)args.Value;
            Filter.DocumentFolderId = SelectedFolder.Id;
            await GetMyFiles();
        }

        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {
            if (value.Key == "Enter")
            {
                await GetMyFiles();
            }
        }

        async Task DownloadFile(string url, Guid documentFileId)
        {
            await _myFileService.UpdateDownloadCountAsync(documentFileId);
            await JS.InvokeVoidAsync("downloadURI", url, DateTime.Now.Date.ToString());
        }

        async void GotoViewDocumentFile(DocumentFileDto dto)
        {
            NewComment = new CreateUpdateCommentDto()
            {
                ContentType = CommentContentType.Note,
                CreatedBy = await GetUserIdAsync(),
                DestinationId = dto.Id,
                CreationDate = DateTime.Now,
                CommentType = CommentType.File
            };
            ViewDocumentFile = dto;
            await InvokeAsync(
                async () =>
                {
                    CommentsDto = await _commentService.GetListWithNavProperties(
                        new CommentFilter() { DestinationId = dto.Id }
                    );
                },
                ActionType.GetList
            );

            await ViewModal.ShowModel();
        }

        async void GotoViewMyFile(Guid id)
        {
            _navigationManager.NavigateTo($"/my-file-detail/{id.ToString()}");
        }

        public async void ShowFile(MyFileDto dto)
        {
            await JS.InvokeAsync<object>("webviewerFunctions.initWebViewer", dto.URL);
        }

        public async void NavigateToTask(MyFileDto file)
        {
            var fileId = await _uploadService.CreateStaticFile(
                new CreateUpdateStaticFileDto()
                {
                    URL = file.URL,
                    Name = file.Name,
                    Path = file.AbsolutePath,
                    Extension = file.Extentions,
                    FileType = Core.Enum.FileTypes.Document
                }
            );
            _navigationManager.NavigateTo($@"tasks?attachedFileId={fileId}");
        }

        public void HideViewModel()
        {
            ViewModal.HideModel();
        }

        void ClosedChip(Guid id)
        {
            SelectedUserIds.Remove(id);
        }
    }
}
