using Blazorise;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Contract.SigningFiles;
using Radzen;
using Radzen.Blazor;
using System;
using BlazorDateRangePicker;
using Contract.IssuingAgencys;
using Contract.DocumentTypes;
using Contract.Base;
using Microsoft.AspNetCore.Components.Web;
using Contract.Comments;
using Contract.Identity.UserManager;
using Domain.Comments;

namespace WebClient.Pages.Admin
{
    public partial class MySigningFile
    {
        public List<SigningFileDto> MySigningFiles { get; set; } =
            new List<SigningFileDto>();


        [Inject]
        IMessageService _messageService { get; set; }

        public SignFileFilterPagingDto Filter { get; set; } = new SignFileFilterPagingDto();


        public string HeaderTitle = "My Signing Files";


        public bool IsLoading { get; set; } = true;
        public Guid UserId { set; get; }

        public int TotalItem { set; get; } = 0;
        public int DefaultPageSize { set; get; } = 20;


        bool allowRowSelectOnRowClick = true;
        public IList<SigningFileDto> selectedSigningFiles;
        public RadzenDataGrid<SigningFileDto> grid;

        public SigningFileDto signFile { set; get; } = new SigningFileDto();
        public string signFileComment { set; get; } = string.Empty;
        public Modal CommentModal;


        public Dictionary<string, DateRange> DateRanges { get; set; } =
         new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public List<IssuingAgencyDto> HierarchicalIssuingAgencies { get; set; } =
           new List<IssuingAgencyDto>();

        public List<IssuingAgencyDto> IssuingAgencies { get; set; } = new List<IssuingAgencyDto>();

        public List<DocumentTypeDto> FileTypes { get; set; } = new List<DocumentTypeDto>();
        public List<DocumentTypeDto> HierarchicalFileTypes { get; set; } =
            new List<DocumentTypeDto>();

        public List<DropDownListBoolBase> ReceiverSignDataFilters = new List<DropDownListBoolBase>()
        {
            new DropDownListBoolBase()
            {
                Text ="Đã ký",
                Value = true,
            },new DropDownListBoolBase()
            {
                Text ="Chưa ký",
                Value = false,
            }
        };


        public CreateUpdateCommentDto NewComment = new CreateUpdateCommentDto();
        public List<CommentWithNavPropertiesDto> CommentsDto =
       new List<CommentWithNavPropertiesDto>();

        public MySigningFile() { }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(
                    async () =>
                    {
                        HeaderTitle = @L["MySigningFile"];
                        UserId = await GetUserIdAsync();
                        await GetIssuingAgencies();
                        await InitTime();
                        await GetFileTypes();
                         await GetMySigningFiles();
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

        async Task OnEnterKeyPressed(KeyboardEventArgs value)
        {
            if (value.Key == "Enter")
            {
                await GetMySigningFiles();
            }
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

        public async Task GetIssuingAgencies()
        {
            IssuingAgencies = await _issuingAgencyService.GetListAsync();
            var roots = IssuingAgencies.Where(x => x.ParentCode == null);
            foreach (var item in roots)
            {
                TransformHierarchicalTreeOfAgencies(item, 0, HierarchicalIssuingAgencies);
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
            (Filter.StartDay, Filter.EndDay) = GetDateTimeFromOffSet(
                Timeline.StartDay,
                Timeline.EndDay
            );
            await GetMySigningFiles();
        }

        public async Task GetMySigningFiles(LoadDataArgs? args = null)
        {

            IsLoading = true;
            Filter.UserId = UserId;

            if (args != null)
            {
                DefaultPageSize = args.Top ?? 20;
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? DefaultPageSize;
            }

            var result = await _mySigningFileService.GetListAsync(Filter);

            await Task.Yield();

            if (result.IsSuccess == true)
            {
                MySigningFiles = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;
        }


        public async Task GetMySigningFiles()
        {

            IsLoading = true;
            Filter.UserId = UserId;


            var result = await _mySigningFileService.GetListAsync(Filter);
            await Task.Yield();

            if (result.IsSuccess == true)
            {
                MySigningFiles = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;
        }


        public async Task ShowModalComment(SigningFileDto signingFile)
        {
            signFile = signingFile;
            await CommentModal.Show();
        }

        public async Task HideCommentModal()
        {
            signFileComment = string.Empty;
            await CommentModal.Hide();
        }

        public async Task SignSingleFile()
        {
            try
            {
                IsLoading = true;

                var result = await InvokeAsync(
                    async () =>
                    {
                        var signFileResult = await _mySigningFileService.Sign(
                            new UserSignRequest { Comment = signFileComment, UserId = UserId, FielId = signFile.FileId, Order = signFile.Order }
                        );

                        if (signFileResult.IsSuccess)
                        {
                            NotifyMessage(NotificationSeverity.Success, "Ký thành công", 2000);
                            signFile = null;
                            await HideCommentModal();
                            await GetMySigningFiles();
                            IsLoading = false;
                        }
                        else
                        {
                            NotifyMessage(NotificationSeverity.Error, signFileResult.Message, 2000);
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





        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }

        public void SignFiles()
        {

        }

        public async Task ShowFile(SigningFileDto dto)
        {
            await jsRuntime.InvokeAsync<object>("open", $"/document-file-detail/{dto.FileId}", "_blank");

        }





    }
}
