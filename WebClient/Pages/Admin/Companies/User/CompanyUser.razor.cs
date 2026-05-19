using Contract;
using Contract.Identity.UserManager;
using Core.Enum;
using Domain.Identity.Users;
using Radzen;
using Volo.Abp.Users;

namespace WebClient.Pages.Admin.Companies.User
{
    public partial class CompanyUser
    {
         public string HeaderTitle = "Company Users";
        public List<UserWithNavigationPropertiesDto> Users { get; set; } = new List<UserWithNavigationPropertiesDto>();
        private UserCompanyFilter Filter = new UserCompanyFilter();
        public int DefaultPageSize { set; get; } = 20;
        public int TotalItem { set; get; } = 0;
        public bool IsLoading { get; set; } = true;
        protected override async Task OnInitializedAsync()
        {
           
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            Filter.Take = DefaultPageSize;
            if (firstRender)
            {
                IsLoading = true;
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Company Users"];
                    await GetUsers();
                    StateHasChanged();
                }, ActionType.LoadData, false);
                IsLoading = false;
            }
        }

        public async Task GetUsers(LoadDataArgs? args = null)
        {
            IsLoading = true;
            if (args != null)
            {
                DefaultPageSize = args.Top ?? 20;
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? DefaultPageSize;

                if (args.Filters != null)
                {
                    Filter.FilterText = null;

                    foreach (var filter in args.Filters)
                    {
                        switch (filter.Property)
                        {
                            case "User.UserName":
                                Filter.UserName = (string)filter.FilterValue;
                                break;

                            case "User.UserCode":
                                Filter.UserCode = (string)filter.FilterValue;
                                break;
                            case "User.FirstName":
                                Filter.FirstName = (string)filter.FilterValue;
                                break;

                            case "User.LastName":
                                Filter.LastName = (string)filter.FilterValue;
                                break;
                        }
                      
                    }
                }
            }
            
            var authstate = await _authenticationStateAsync.GetAuthenticationStateAsync();
            var user = authstate.User;

            int companyId = int.TryParse(user.Claims.FirstOrDefault(x => x.Type.EndsWith("CompanyId"))?.Value ?? "0", out int companyIdValue) ? companyIdValue : 0;

            Filter.CompanyId = companyId;

            Users = await _userCompanyService.GetUserCompanyListWithNavigationAsync(Filter);
            TotalItem = Users.Count > 0 ? Users.FirstOrDefault().Count : 0;
            IsLoading = false;
        }
        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }


        public void GoToDetailPage(Guid id)
        {
            IsLoading = true;
            _navigationManager.NavigateTo($"/company-users/{id}");
        }

    }
}