using Blazorise;
using Contract;
using Contract.Companies;
using Contract.Identity.UserManager;
using Contract.TheKhachHang;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Admin
{
    public partial class CustomerCardPage
    {
        public List<CustomerCardDto> CustomerCardList = new List<CustomerCardDto>();
        public CreateUpdateCustomerCardDto CustomerCardModel = new CreateUpdateCustomerCardDto();
        public int EditCustomerCardId { get; set; }
        [Inject] IMessageService _messageService { get; set; }

        public Modal CreateOrUpdateModal;
        public string HeaderTitle = "Danh sách đăng ký thẻ";
        public IEnumerable<string> Claims = new List<string>();
        public Guid? CreateOrUpdateBy { get; set; }
        private BaseFilterPagingDto Filter = new BaseFilterPagingDto();
        public int DefaultPageSize { set; get; } = 20;
        public int TotalItem { set; get; } = 0;
        public bool IsLoading { get; set; } = true;

        public IEnumerable<UserDto> Users = new List<UserDto>();
        public List<CompanyDto> Companies { get; set; } = new List<CompanyDto>();
        public List<CardTypeDto> CardTypes { get; set; } = new List<CardTypeDto>();
        public CustomerCardPage()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["CustomerCard"];
                    CreateOrUpdateBy = await GetUserIdAsync();

                    await GetCompanies();
                    await GetUsers(null);
                    await GetCardTypes();
                    await GetCustomerCardList();
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);

            }
        }

        public async Task GetCardTypes()
        {
            try
            {
                var result = await _cardTypeService.GetListAsync(new BaseFilterPagingDto
                {
                    FilterText = string.Empty,
                });
                if (result.IsSuccess == true)
                {
                    CardTypes = result.Data.Result;
                    StateHasChanged();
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

        public void CompanyChanged()
        {
            Users = new List<UserDto>();
            CustomerCardModel.UserId = null;
            CustomerCardModel.No = string.Empty;
            StateHasChanged();
        }
        public void UserChanged()
        {
            CustomerCardModel.No = Users != null ? Users.FirstOrDefault(x => x.Id == CustomerCardModel.UserId)?.UserCode : string.Empty;
            StateHasChanged();
        }

        public async Task GetUsers(LoadDataArgs args)
        {
            if (CustomerCardModel.CompanyId.HasValue)
            {
                var result = await _userManagerService.GetUserCompanyListWithNavigationAsync(new UserCompanyFilter()
                {
                    CompanyId = CustomerCardModel.CompanyId.HasValue ? CustomerCardModel.CompanyId.Value : 0,
                    FilterText = args != null && !string.IsNullOrEmpty(args.Filter) ? args.Filter : string.Empty,
                });
                Users = result != null ? result.Select(x => x.User).ToList() : new List<UserDto>();
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, "Vui lòng chọn công ty trước khi chọn người dùng", 2000);
            }
        }
        public async Task GetCompanies()
        {
            Companies = await _companyService.GetListAsync();
            CustomerCardModel.CompanyId = Companies.FirstOrDefault()?.Id;
        }

        public async Task GetCustomerCardList(LoadDataArgs? args = null)
        {

            IsLoading = true;
            Filter = new BaseFilterPagingDto();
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
                        if (nameof(Filter.Code) == filter.Property)
                            Filter.Code = (string)filter.FilterValue;
                        if (nameof(Filter.UserFullName) == filter.Property)
                            Filter.UserFullName = (string)filter.FilterValue;
                        if (nameof(Filter.CompanyName) == filter.Property)
                            Filter.CompanyName = (string)filter.FilterValue;
                        if (nameof(Filter.No) == filter.Property)
                            Filter.No = (string)filter.FilterValue;
                        if (nameof(Filter.No) == filter.Property)
                            Filter.No = (string)filter.FilterValue;
                        if (nameof(Filter.Description) == filter.Property)
                            Filter.Description = (string)filter.FilterValue;
                    }
                }

            }

            var result = await _customerCardService.GetListAsync(Filter);
            await Task.Yield();

            if (result.IsSuccess == true)
            {
                CustomerCardList = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;
            StateHasChanged();
        }

        public async Task CreateOrUpdateCustomerCard()
        {
            if (CustomerCardModel.Id.HasValue && CustomerCardModel.Id > 0)
            {
                await InvokeAsync(async () =>
                {
                    CustomerCardModel.UpdatedBy = CreateOrUpdateBy;
                    var updatedResult = await _customerCardService.UpdateAsync(input: CustomerCardModel, id: CustomerCardModel.Id.Value);
                    if (!updatedResult.IsSuccess)
                    {
                        NotifyMessage(NotificationSeverity.Error, updatedResult.Message, 2000);
                        return;
                    }
                    else
                    {
                        HideModal();
                        await GetCustomerCardList();
                        return;
                    }
                }, ActionType.Update, true);
            }
            else
            {
                if (CustomerCardModel.UserId.HasValue && CustomerCardModel.UserId.Value != Guid.Empty)
                {
                    CustomerCardModel.CreatedBy = CreateOrUpdateBy;
                    var checkExistResult = await _customerCardService.CheckExistByUserAsync(CustomerCardModel.UserId.Value);
                    if (checkExistResult.IsSuccess)
                    {
                        HideModal();
                        //show confirm dialog 
                        var confirmed = await DialogService.Confirm($"Khách hàng đã có thẻ và hết hạn, bạn có muốn tạo mới thẻ không?", "Thông báo",
                            new ConfirmOptions() { OkButtonText = "Tạo", CancelButtonText = "Hủy" });
                        if (confirmed.HasValue && confirmed.Value)
                        {
                            await ExecuteAdd();
                        }
                        else
                        {
                            await CreateOrUpdateModal.Show();
                        }
                    }
                    else
                    {
                        if (checkExistResult.Data != null)
                        {
                            NotifyMessage(NotificationSeverity.Warning, checkExistResult.Message, 2000);
                            return;
                        }
                        else
                        {
                            await ExecuteAdd();
                        }
                    }
                }
                else
                {
                    NotifyMessage(NotificationSeverity.Error, "Vui lòng chọn khách hàng trước khi tạo thẻ", 2000);
                    return;
                }
            }
        }


        public async Task ExecuteAdd()
        {
            await InvokeAsync(async () =>
            {
                CustomerCardModel.UpdatedBy = CreateOrUpdateBy;
                var createdResult = await _customerCardService.CreateAsync(input: CustomerCardModel);
                if (!createdResult.IsSuccess)
                {
                    NotifyMessage(NotificationSeverity.Error, createdResult.Message, 2000);
                    return;
                }
                else
                {
                    HideModal();
                    await GetCustomerCardList();
                    return;
                }
            }, ActionType.Create, true);
        }

        public async Task DeleteCustomerCard(int id)
        {
            await InvokeAsync(async () =>
            {
                await _customerCardService.DeleteAsync(id);
                await GetCustomerCardList();
            }, ActionType.Delete, true);
        }

        public async Task ShowConfirmMessage(int id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteCustomerCard(id);
            }
        }

        public async Task ShowModal(int? id)
        {
            if (id == null || id.Value == 0)
            {
                CustomerCardModel = new CreateUpdateCustomerCardDto();
            }
            else
            {
                var res = await _customerCardService.GetListAsync(new BaseFilterPagingDto { IntId = id.Value });
                var item = res.Data.Result.FirstOrDefault();
                CustomerCardModel = item != null ? ObjectMapper.Map<CustomerCardDto, CreateUpdateCustomerCardDto>(item) : new CreateUpdateCustomerCardDto();
            }
            await CreateOrUpdateModal.Show();
        }

        public void HideModal()
        {
            CreateOrUpdateModal.Hide();
        }
    }
}