using Blazorise;
using Contract.Identity.UserManager;
using Contract.TemplateSignFiles;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Admin
{
    public partial class TemplateSignFile
    {
        public List<TemplateSignFileDto> TemplateSignFiles { get; set; } = new List<TemplateSignFileDto>();
        public TemplateSignFilePagingDto Filter { get; set; } = new TemplateSignFilePagingDto();
        [Inject] IMessageService _messageService { get; set; }
        public Modal CreateUpdateModal;
        public string HeaderTitle { get; set; } = "";
        public bool IsLoading { get; set; } = true;
        public IEnumerable<UserIdentityDto> Users { get; set; } = new List<UserIdentityDto>();
        public bool IsAdmin { get; set; }
        public int TotalItem { set; get; } = 0;
        public int DefaultPageSize { set; get; } = 20;
        public IEnumerable<int> PageSizeOptions = new int[] { 5, 10, 20, 30 };

        public TemplateSignFile()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                IsLoading = true;
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["TemplateSignFile"];
                    Filter.Take = DefaultPageSize;
                    await GetTemplates();
                    var roles = await GetUserRolesAsync();
                    if (roles.Contains("ADMIN"))
                    {
                        IsAdmin = true;
                    }
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }


        public async Task GetTemplates(LoadDataArgs? args = null)
        {
            IsLoading = true;
            if (!IsAdmin)
            {
                Filter.CreateById = await GetUserIdAsync();
            }

            if (args != null)
            {
                DefaultPageSize = args.Top ?? 20;
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? DefaultPageSize;

                if (args.Filters != null)
                {
                    Filter.Code = null;
                    Filter.Name = null;
                   
                    foreach (var filter in args.Filters)
                    {
                        if (nameof(Filter.Code) == filter.Property)
                            Filter.Code = (string)filter.FilterValue;

                        if (nameof(Filter.Name) == filter.Property)
                            Filter.Name = (string)filter.FilterValue;
                    }
                }
            }

            var result = await _templateSignFileService.GetListAsync(Filter);
            if (result.IsSuccess)
            {
                TemplateSignFiles = result.Data;
                TotalItem = result.TotalItems != null ? result.TotalItems.Value : 0;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
            }

            IsLoading = false;
        }

        public async Task Delete(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _templateSignFileService.DeleteAsync(id);
                await GetTemplates();
            }, ActionType.Delete, true);
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await Delete(id);
            }
        }

        async Task CreateOrUpdate(Guid? id)
        {
            _navigationManager.NavigateTo($"/create-update-template-sign-file/{id.ToString()}");
        }
    }
}