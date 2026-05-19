
using BlazorDateRangePicker;
using Blazorise;
using Contract.Comments;
using Contract.Departments;
using Contract.DocumentFiles;
using Contract.DocumentTypes;
using Contract.FileFolders;
using Contract.Files;
using Contract.Identity.UserManager;
using Contract.IssuingAgencys;
using Contract.SendingFiles;
using Core.Enum;
using Core.Extension;
using Core.Helper;
using Domain.Identity.Users;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Components;
using WebClient.Exceptions;
using WebClient.Helper;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class DocumentFile
    {
        public List<DocumentFileWithNavPropertiesDto> DocumentFileWithNavProperties { get; set; } =
            new List<DocumentFileWithNavPropertiesDto>();

        public List<DocumentTypeDto> FileTypes { get; set; } = new List<DocumentTypeDto>();
        public List<DocumentTypeDto> HierarchicalFileTypes { get; set; } =
            new List<DocumentTypeDto>();

        public List<IssuingAgencyDto> IssuingAgencies { get; set; } = new List<IssuingAgencyDto>();
        public List<IssuingAgencyDto> HierarchicalIssuingAgencies { get; set; } =
            new List<IssuingAgencyDto>();

        public List<FileFolderDto> FolderTree { get; set; } = new List<FileFolderDto>();
        public List<FileFolderDto> HierarchicalFileFolders { get; set; } =
            new List<FileFolderDto>();

        public IEnumerable<DepartmentDto> HierarchicalDepartments { get; set; } =
            new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();

        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public List<Guid> SelectedUserIds = new List<Guid>();

        public CreateUpdateDocumentFileDto NewDocumentFile { get; set; } =
            new CreateUpdateDocumentFileDto();
        public CreateUpdateDocumentFileDto EditingDocumentFile { get; set; } =
            new CreateUpdateDocumentFileDto();
        public SelectedDeletionRequestDto DeletionRequestDto = new SelectedDeletionRequestDto();
        public DocumentFileDto ViewDocumentFile { get; set; } = new DocumentFileDto();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<CommentWithNavPropertiesDto> CommentsDto =
            new List<CommentWithNavPropertiesDto>();

        public DocumentFileDto DocumentFileDto { get; set; } = new DocumentFileDto();

        public FileFolderDto SelectedFolder { get; set; } = new FileFolderDto();
        public List<FileFolderDto> Folders { get; set; } = new List<FileFolderDto>();
        public Dictionary<string, DateRange> DateRanges { get; set; } =
            new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public Guid EditingDocumentFileId { get; set; }

        [Inject]
        IMessageService _messageService { get; set; }

        public DocumentFileFilter Filter { get; set; } = new DocumentFileFilter();

        public Modal CreateModal;
        public Modal EditingModal;
        public RZModel DeletionModal;

        public RZModel ViewModal;
        public RZModel SendingFileModel;

        public string HeaderTitle = "Document File";

        public IBrowserFile? NewFile { get; set; }

        public IBrowserFile? PdfFile { get; set; }

        public IBrowserFile? EditingFile { get; set; }
        public bool IsLoading { get; set; } = true;
        public bool IsVisible { get; set; }
        public string UserName { set; get; }

        bool sidebar1Expanded = true;
        bool sidebar2Expanded = true;
        bool sidebar3Expanded = true;
        bool sidebar4Expanded = true;
        bool sidebar5Expanded = true;
        bool sidebar6Expanded = true;
        bool showViewerPDF = false;

        public DocumentFile() { }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = @L["DocumentFile"];
                    UserName = await GetUserNameAsync();
                    // UserName = await GetUserName_Times_viewfile();
                    await InitTime();
                    await GetDocumentFiles();
                    await GetFileTypes();
                    await GetIssuingAgencies();
                    await GetFileFolders();
                    await GetDepartments();
                    await GetUsers();
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);

                await InvokeAsync(async () =>
                {
                    if (!string.IsNullOrEmpty(FileUrl))
                    {
                        ShowNewModal();
                        await JS.InvokeVoidAsync("downloadAndTriggerFileInput", FileUrl, Path.GetFileName(FileUrl));
                    }
                }, ActionType.UploadFile, true);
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

        public async Task GetDocumentFiles()
        {
            IsLoading = true;
            DocumentFileWithNavProperties =
                await _documentFileService.GetListWithNavPropertiesAsync(Filter);
            IsLoading = false;
        }

        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoAsync();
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

                    if (NewFile.ContentType.Contains("pdf"))
                    {
                        PdfFile = NewFile;

                        var fileDto = await _uploadService.UploadDocumentFile(PdfFile);

                        NewDocumentFile.AbsolutePath = fileDto.Path;
                        NewDocumentFile.FileName = fileDto.FileName;
                        NewDocumentFile.Extentions = fileDto.Extension;
                        NewDocumentFile.URL = fileDto.Url;
                        NewDocumentFile.CreatedByUserName = UserName;

                        // await JS.InvokeAsync<object>(
                        //     "webviewerFunctions.initWebViewer",
                        //     fileDto.Url
                        // );
                        showViewerPDF = true;
                    }
                },
                ActionType.UploadFile
            );
        }

        async Task OnChangeFileAtEditingModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    EditingFile = null;
                    EditingFile = e.File;
                    if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                        throw new FailedOperation(@L["FileSoBig"]);
                    if (EditingFile.ContentType.Contains("pdf"))
                    {
                        //FileBytes = await GetByteDataAsync(EditingFile);
                        var fileDto = await _uploadService.UploadDocumentFile(EditingFile);
                        EditingDocumentFile.AbsolutePath = fileDto.Path;
                        EditingDocumentFile.FileName = fileDto.FileName;
                        EditingDocumentFile.Extentions = fileDto.Extension;
                        EditingDocumentFile.URL = fileDto.Url;

                        // await JS.InvokeAsync<object>(
                        //     "webviewerFunctions.initWebViewer",
                        //     fileDto.Url
                        // );
                        showViewerPDF = true;
                    }
                },
                ActionType.UploadFile,
                false
            );
        }

        public async Task CreateDocumentFile()
        {
            await InvokeAsync(
                async () =>
                {
                    if (NewFile is null)
                    {
                        throw new FailedOperation(L["NotAnyImportFile"]);
                    }

                    NewDocumentFile.CreatedByUserName = UserName;
                    if (NewDocumentFile != null && NewDocumentFile.URL != string.Empty)
                    {
                        await _documentFileService.CreateAsync(input: NewDocumentFile);
                    }
                    HideNewModal();
                    await GetDocumentFiles();
                },
                ActionType.Create,
                true
            );
        }

        public async Task UpdateDocumentFile()
        {
            await InvokeAsync(
                async () =>
                {
                    if (EditingDocumentFile.URL != string.Empty)
                    {
                        EditingDocumentFile.IsModify = await GetUserIdAsync();
                        await _documentFileService.UpdateAsync(
                            EditingDocumentFile,
                            EditingDocumentFileId
                        );
                    }

                    HideEditingModal();
                    await GetDocumentFiles();
                },
                ActionType.Update,
                true
            );
        }

        public async Task ShowSendingFile(DocumentFileDto dto)
        {
            SelectedDepartments = new List<DepartmentDto>();
            SelectedUserIds = new List<Guid>();
            DocumentFileDto = dto;
            await SendingFileModel.ShowModel();
        }

        public void ShowNewModal()
        {

            NewDocumentFile = new CreateUpdateDocumentFileDto();
            NewDocumentFile.StorageCode = GetStorageCodeFromConfigCode();
            NewFile = null;
            CreateModal.Show();
        }

        private string GetStorageCodeFromConfigCode()
        {
            string storageCode = RandomCodeHelper.GenerateRandomCode(0, 10, 4);
            return storageCode;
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

        public async Task DeleteDocumentFile()
        {
            await InvokeAsync(
                async () =>
                {
                    await _documentFileService.DeleteByOptionsAsync(DeletionRequestDto);
                    HideDeletionModal();
                    await GetDocumentFiles();
                },
                ActionType.Delete,
                true
            );
        }

        public void HideDeletionModal()
        {
            DeletionModal.HideModel();
        }

        public Task ShowEditingModal(DocumentFileDto dto)
        {
            EditingDocumentFile = new CreateUpdateDocumentFileDto();
            EditingDocumentFile = ObjectMapper.Map<DocumentFileDto, CreateUpdateDocumentFileDto>(
                dto
            );
            EditingDocumentFileId = dto.Id;
            EditingFile = null;
            return EditingModal.Show();
        }

        public void HideEditingModal()
        {
            EditingModal.Hide();
        }

        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
            await GetDocumentFiles();
        }

        public async Task OnChangeSelectedAgency(object value)
        {
            await GetDocumentFiles();
        }

        public async Task OnChangeSelectedType(object value)
        {
            await GetDocumentFiles();
        }

        async Task OnChangeSelectedFolder(TreeEventArgs args)
        {
            SelectedFolder = (FileFolderDto)args.Value;
            Filter.DocumentFolderId = SelectedFolder.Id;
            await GetDocumentFiles();
        }

        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {
            if (value.Key == "Enter")
            {
                await GetDocumentFiles();
            }
        }

        async Task DownloadFile(string url, Guid documentFileId)
        {
            await _documentFileService.UpdateDownloadCountAsync(documentFileId);
            await JS.InvokeVoidAsync("downloadURI", url, DateTime.Now.Date.ToString());
        }

        public async Task CreateSendingFiles(Guid fileId)
        {
            await InvokeAsync(
                async () =>
                {
                    var request = new SendingFileRequest()
                    {
                        Sender = await GetUserIdAsync(),
                        DepartmentIds = (SelectedDepartments.OfType<DepartmentDto>())
                            .Where(x => x.ChildDepartment.Count == 0)
                            .Select(x => x.Id)
                            .ToList(),
                        DefineUsers = SelectedUserIds.ToList(),
                        FileId = fileId,
                    };

                    await _sendingFileService.SendNotificationForDepartmentUsersAndDefineUsers(
                        request
                    );
                    await GetDocumentFiles();
                    SendingFileModel.HideModel();
                    //COMMENT-LOG
                    var DepName = (SelectedDepartments.OfType<DepartmentDto>())
                            .Select(x => x.Name);
                    string result = string.Join(" | ", DepName);
                    NewComment.ContentType = CommentContentType.Note;
                    NewComment.CreatedBy = await GetUserIdAsync();
                    NewComment.DestinationId = DocumentFileDto.Id;
                    NewComment.CreationDate = DateTime.Now;
                    NewComment.CommentType = CommentType.File;
                    NewComment.Content = "Gửi: " + result;

                    var comment = await _commentService.CreateAsync(NewComment);
                },
                ActionType.Send,
                true
            );
        }

        async Task SendComment()
        {
            if (!NewComment.Content.IsNullOrWhiteSpace())
            {
                await InvokeAsync(
                    async () =>
                    {
                        var comment = await _commentService.CreateAsync(NewComment);
                        NewComment.Content = "";
                        CommentsDto.AddFirst(
                            new CommentWithNavPropertiesDto()
                            {
                                User = new UserIdentityDto()
                                {
                                    FullName = "You commented",
                                    Id = await GetUserIdAsync()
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

        async void GotoSignDocumentFile(DocumentFileDto dto)
        {
            _navigationManager.NavigateTo($"/document-file-detail/{dto.Id}");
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
            await InvokeAsync(async () =>
            {
                CommentsDto = await _commentService
                    .GetListWithNavProperties(new CommentFilter() { DestinationId = dto.Id });
            }, ActionType.GetList);

            await ViewModal.ShowModel();
        }

        public async void ShowFile(DocumentFileDto dto)
        {
            await JS.InvokeAsync<object>("webviewerFunctions.initWebViewer", dto.URL);
        }

        public async void NavigateToTask(DocumentFileDto file)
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

        async void ExportData()
        {
            var rows = new List<DocumentFileRowExcel>();
            foreach (var item in DocumentFileWithNavProperties)
            {
                rows.Add(
                    new DocumentFileRowExcel()
                    {
                        Id = item.File.Id.ToString(),
                        IsSentFile = item.IsSentFile ? "Đã gữi" : "Chưa gữi",
                        Name = item.File.Name,
                        Code = item.File.Code,
                        StorageCode = item.File.StorageCode,
                        IssuingAgency = item.IssuingAgency.Name,
                        DocumentType = item.DocumentType.Name,
                        Note = item.DocumentType.Note,
                        PublicationDate = $"{item.File.PublicationDate:dd/MM/yyyy}",
                        CreationDate = $"{item.File.CreationDate:dd/MM/yyyy}",
                    }
                );
            }

            var bytes = ExportHelper.GenerateDocumentExcelBytes(
                rows,
                L,
                typeof(DocumentFileRowExcel)
            );
            await _downloadFileService.DownloadFileAsync(bytes, "xlsx", "document-report");
        }

        void ClosedChip(Guid id)
        {
            SelectedUserIds.Remove(id);
        }
    }

    public class DocumentFileRowExcel
    {
        public string Id { get; set; }

        public string IsSentFile { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string StorageCode { get; set; }
        public string IssuingAgency { get; set; }
        public string DocumentType { get; set; }
        public string Note { get; set; }
        public string PublicationDate { get; set; }
        public string CreationDate { get; set; }
    }
}
