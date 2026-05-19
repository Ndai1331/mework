using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorDateRangePicker;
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
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Components;
using WebClient.LanguageResources;

namespace WebClient.Pages.Admin
{
    public partial class SharedWithMe
    {
        public List<DocumentFileWithNavPropertiesDto> DocumentFileWithNavProperties { get; set; } = new List<DocumentFileWithNavPropertiesDto>();
        public string HeaderTitle = "Shared With Me";
        
        public List<FileFolderDto> Folders { get; set; }  = new List<FileFolderDto>();
        public List<FileFolderDto> FolderTree { get; set; }  = new List<FileFolderDto>();
        public List<FileFolderDto> HierarchicalFileFolders { get; set; } = new List<FileFolderDto>();
        
        public List<DocumentTypeDto> FileTypes { get; set; } = new List<DocumentTypeDto>();
        public List<DocumentTypeDto> HierarchicalFileTypes { get; set; } = new List<DocumentTypeDto>();

        public List<IssuingAgencyDto> IssuingAgencies { get; set; } = new List<IssuingAgencyDto>();
        public List<IssuingAgencyDto> HierarchicalIssuingAgencies { get; set; } = new List<IssuingAgencyDto>();
        public FileFolderDto SelectedFolder { get; set; }  = new FileFolderDto();
        public DocumentFileFilter Filter { get; set; } = new DocumentFileFilter();
        
        public RZModel SendingFileModel;
        public IEnumerable<DepartmentDto> HierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();
        public IEnumerable<UserIdentityDto> Users = new List<UserIdentityDto>();
        public IEnumerable<Guid> SelectedUserIds = new List<Guid>();
        public DocumentFileDto DocumentFileDto { get; set; } = new DocumentFileDto();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public DocumentFileDto ViewDocumentFile { get; set; } = new DocumentFileDto();
        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<CommentWithNavPropertiesDto> CommentsDto = new List<CommentWithNavPropertiesDto>();
        public RZModel ViewModal;
        public bool IsVisible { get; set; }

        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public string UserName { set; get; }



        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                
                await InvokeAsync(async () =>
                {

                    HeaderTitle = L["SharedWithMe"];
                    DateRanges = await GetDateRangePickers();
                    UserName = await GetUserName_Times_viewfile();
                    await GetDocumentFiles();
                    await GetFileFolders();
                    await GetDepartments();
                    await GetUsers();
                    await GetFileTypes();
                    await GetIssuingAgencies();
                    StateHasChanged();



                },ActionType.LoadData);

                
            }
        }
        
        public async Task GetDocumentFiles()
        {
            Filter.UserId =  await GetUserIdAsync();
            DocumentFileWithNavProperties = await _documentFileService.GetSharedListWithMeAsync(Filter);
        }
        public async Task GetUsers()
        {
            Users = await _userManagerService.GetBasicUserInfoAsync();
        }

        public async Task GetFileTypes()
        {
            FileTypes = await _documentTypeService.GetListAsync();
            
            var roots = 
                FileTypes.
                    Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfTypes(item,0,HierarchicalFileTypes);
            }
            
        }

        public async Task GetIssuingAgencies()
        {
            IssuingAgencies = await _issuingAgencyService.GetListAsync();
            var roots = 
                IssuingAgencies.
                    Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfAgencies(item,0,HierarchicalIssuingAgencies);
            }
            
        }

        public void TransformHierarchicalTreeOfAgencies(IssuingAgencyDto root,int level ,List<IssuingAgencyDto> hierarchicalIssuingAgencies)
        {
  
            var icon = SetSpaceByLevel(level);
            root.Name = icon + root.Name; 
            hierarchicalIssuingAgencies.Add(root);
            var childNode = IssuingAgencies.
                Where(x => x.ParentCode == root.Id);

            foreach (var item in childNode)
            {
               
                TransformHierarchicalTreeOfAgencies(item,level + 1,hierarchicalIssuingAgencies);
            }
            
        }
        public void TransformHierarchicalTreeOfTypes(DocumentTypeDto root,int level ,List<DocumentTypeDto> hierarchicalTypes)
        {
  
            var icon = SetSpaceByLevel(level);
            root.Name = icon + root.Name; 
            hierarchicalTypes.Add(root);
            var childNode = FileTypes.
                Where(x => x.ParentCode == root.Id);

            foreach (var item in childNode)
            {
                
                TransformHierarchicalTreeOfTypes(item,level + 1,hierarchicalTypes);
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
        
        public async Task OnChangedDate()
        {
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(Timeline.StartDay,Timeline.EndDay);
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
        
        // public async Task ViewDocumentFile(DocumentFileWithNavPropertiesDto dto)
        // {
        //     dto.SendingFile.Status = true;
        //     var sendingFile = ObjectMapper.Map<SendingFileDto,CreateUpdateSendingFileDto>(dto.SendingFile);
        //     await _sendingFileService.UpdateAsync(sendingFile, dto.SendingFile.Id);
        //     _navigationManager.NavigateTo($"view-document-file?fileId={dto.File.Id}");
        // }
        
        public async Task GetFileFolders()
        {
            Folders =await _fileFolderService.GetListAsync();
            
            foreach (var item in Folders)
            {
                var childFolders = 
                    Folders.Where(x => x.ParentCode == item.Id).ToList();
                item.ChildFolders = childFolders;
            }
            FolderTree = Folders.Where(x => x.ParentCode == null).ToList();
        }

        
        async Task OnChangeSelectedFolder(TreeEventArgs args)
        {
            SelectedFolder = (FileFolderDto) args.Value;
            Filter.DocumentFolderId = SelectedFolder.Id;
            await GetDocumentFiles();
        }

        public async Task GetDepartments()
        {
            Departments = await _departmentService.GetListAsync();
            HierarchicalDepartments = Departments;
            foreach (var item in HierarchicalDepartments)
            {
                var childDepartments = 
                    HierarchicalDepartments.Where(x => x.ParentCode == item.Id).ToList();
                item.ChildDepartment = childDepartments;
            }
            HierarchicalDepartments = HierarchicalDepartments.Where(x => x.ParentCode == null);
            
        }
        
        
        public async Task CreateSendingFiles(Guid fileId)
        {
            await  InvokeAsync(async () =>
            {
                var request = new SendingFileRequest()
                {
                    Sender = await GetUserIdAsync(),
                    DepartmentIds =  (SelectedDepartments.OfType<DepartmentDto>())
                        .Where(x => x.ChildDepartment.Count == 0)
                        .Select(x => x.Id).ToList(),
                    DefineUsers = SelectedUserIds.ToList(),
                    FileId = fileId,
                };

                await _sendingFileService.SendNotificationForDepartmentUsersAndDefineUsers(request);
                
                SendingFileModel.HideModel();
            }, ActionType.Send, true);
        }
        
        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {
            
            if (value.Key == "Enter")
            {
                await GetDocumentFiles();
            }
        }
        
        public async Task ShowSendingFile(DocumentFileDto dto)
        {
            SelectedDepartments = new List<DepartmentDto>();
            SelectedUserIds = new List<Guid>();
            DocumentFileDto = dto;
            await SendingFileModel.ShowModel();
        }
        
        
            async Task SendComment()
                {
                    if (!NewComment.Content.IsNullOrWhiteSpace())
                    {
                        await InvokeAsync(async () =>
                        {
                            var comment = await _commentService.CreateAsync(NewComment);
                            NewComment.Content = "";
                            CommentsDto.AddFirst(new CommentWithNavPropertiesDto()
                            {
                                User = new UserIdentityDto() {FullName = "You commented", Id = await GetUserIdAsync()},
                                Comment = comment
                            });
                        }, ActionType.Create);
                    }
                }
        
            
            
                async Task ViewDownloadFile(string url,Guid documentFileId)
                {
                    ViewDocumentFile.DownloadCount += 1;
                    await JS.InvokeVoidAsync("downloadURI", url,DateTime.Now.Date.ToString());
                    await _documentFileService.UpdateDownloadCountAsync(documentFileId);
                    StateHasChanged();
                }
                
                async  Task PrintFile(Guid documentFileId)
                {
                    ViewDocumentFile.PrintCount += 1;
                    await _documentFileService.UpdatePrintCountAsync(documentFileId);
                    await JS.InvokeVoidAsync("printAsFile", "bv-199");
                }
              
                async Task GotoViewDocumentFile(DocumentFileWithNavPropertiesDto dto)
                {
                    if (!dto.SendingFile.Status)
                    {
                        dto.SendingFile.Status = true;
                        var sendingFile = ObjectMapper.Map<SendingFileDto,CreateUpdateSendingFileDto>(dto.SendingFile);
                        await _sendingFileService.UpdateAsync(sendingFile, dto.SendingFile.Id);
                    }
                    
                    NewComment = new CreateUpdateCommentDto()
                    {
                        ContentType = CommentContentType.Note,
                        CreatedBy = await GetUserIdAsync(),
                        DestinationId = dto.File.Id,
                        CreationDate = DateTime.Now,
                        CommentType = CommentType.File
                    };
                    ViewDocumentFile = dto.File;
                    await InvokeAsync( async () =>
                    {
                        CommentsDto = await _commentService
                            .GetListWithNavProperties(new CommentFilter() {DestinationId = dto.File.Id});
                    },ActionType.GetList);
               
                    await ViewModal.ShowModel();
                }
        
                public  void HideViewModel()
                {
                    ViewModal.HideModel();
                }
                
                public async void NavigateToTask(DocumentFileDto file)
                {
                    var fileId = await _uploadService.CreateStaticFile(new CreateUpdateStaticFileDto()
                    {
                        URL = file.URL,
                        Name = file.Name,
                        Path = file.AbsolutePath,
                        Extension = file.Extentions,
                        FileType = Core.Enum.FileTypes.Document
                    });
                    _navigationManager.NavigateTo($@"my-task?attachedFileId={fileId}");
                }
        
    }
}