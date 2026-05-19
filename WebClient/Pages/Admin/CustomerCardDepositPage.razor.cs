using Blazorise;
using Contract;
using Contract.TheKhachHang;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;

namespace WebClient.Pages.Admin
{
    public partial class CustomerCardDepositPage
    {
        public List<CustomerCardDepositDto> CustomerCardDepositList = new List<CustomerCardDepositDto>();
        public CreateUpdateCustomerCardDepositDto CustomerCardDepositModel = new CreateUpdateCustomerCardDepositDto();
        [Inject] IMessageService _messageService { get; set; }

        public Modal CreateOrUpdateModal;
        public string HeaderTitle = "Danh sách nạp tiền vào thẻ";
        public string UserCode { set; get; } = string.Empty;
        public Guid? CreateOrUpdateBy { get; set; }
        private BaseFilterPagingDto Filter = new BaseFilterPagingDto();
        public int DefaultPageSize { set; get; } = 20;
        public int TotalItem { set; get; } = 0;
        public bool IsLoading { get; set; } = true;
        public List<CustomerCardDto> CustomerCards { get; set; } = new List<CustomerCardDto>();

        public IBrowserFile? AttachFile { get; set; }

        public CustomerCardDepositPage()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["CustomerCardDeposit"];
                    CreateOrUpdateBy = await GetUserIdAsync();
                    await GetCustomerCards(null);
                    await GetCustomerCardDepositList();
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);

            }
        }

        public async Task GetCustomerCards(LoadDataArgs args)
        {
            var result = await _customerCardService.GetListAsync(new BaseFilterPagingDto()
            {
                IsActive = true,
                FilterText = args != null && !string.IsNullOrEmpty(args.Filter) ? args.Filter : string.Empty,
            });
            if (result.IsSuccess == true)
            {
                CustomerCards = result.Data.Result;
            }
        }

        public void OnCustomerCardChange()
        {
            if (CustomerCardDepositModel.CustomerCardId.HasValue)
            {
                var customerCard = CustomerCards.FirstOrDefault(x => x.Id == CustomerCardDepositModel.CustomerCardId);
                CustomerCardDepositModel.CardValue = customerCard?.Value ?? 0;
                CustomerCardDepositModel.AmountPresent = customerCard?.Balance ?? 0;
                StateHasChanged();
            }
        }

        async Task OnChangeFileAtEditingModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(
                async () =>
                {
                    AttachFile = null;
                    AttachFile = e.File;
                },
                ActionType.UploadFile,
                false
            );
        }
        public async Task OnUserCodeChange(string value)
        {
            UserCode = value;
            var result = await _customerCardService.GetListAsync(new BaseFilterPagingDto()
            {
                IsActive = true,
                UserCode = value,
            });
            if (result.IsSuccess == true)
            {
                CustomerCards = result.Data.Result;
                if (CustomerCards.Count > 0)
                {
                    CustomerCardDepositModel.CustomerCardId = CustomerCards.FirstOrDefault()?.Id;
                    CustomerCardDepositModel.CardValue = CustomerCards.FirstOrDefault()?.Value ?? 0;
                    CustomerCardDepositModel.AmountPresent = CustomerCards.FirstOrDefault()?.Balance ?? 0;
                    StateHasChanged();
                }
                else
                {
                    CustomerCardDepositModel.CustomerCardId = null;
                    CustomerCardDepositModel.CardValue = 0;
                    CustomerCardDepositModel.AmountPresent = 0;
                    NotifyMessage(NotificationSeverity.Error, "Không tìm thấy thẻ khách hàng nào", 2000);
                    StateHasChanged();
                }
            }

        }
        public async Task GetCustomerCardDepositList(LoadDataArgs? args = null)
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
                        if (nameof(Filter.InvoiceNo) == filter.Property)
                            Filter.InvoiceNo = (string)filter.FilterValue;
                        if (nameof(Filter.UserFullName) == filter.Property)
                            Filter.UserFullName = (string)filter.FilterValue;
                        if (nameof(Filter.CustomerCardNo) == filter.Property)
                            Filter.CustomerCardNo = (string)filter.FilterValue;
                        if (nameof(Filter.DepositName) == filter.Property)
                            Filter.DepositName = (string)filter.FilterValue;
                        if (nameof(Filter.CashierName) == filter.Property)
                            Filter.CashierName = (string)filter.FilterValue;
                        if (nameof(Filter.Description) == filter.Property)
                            Filter.Description = (string)filter.FilterValue;
                    }
                }

            }

            var result = await _CustomerCardDepositService.GetListAsync(Filter);
            await Task.Yield();

            if (result.IsSuccess == true)
            {
                CustomerCardDepositList = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;
            StateHasChanged();
        }

        public async Task CreateOrUpdateCustomerCardDeposit()
        {
            if (!CheckDepositAmount())
            {
                await CreateOrUpdateModal.Hide();

                var confirmed = await DialogService.Confirm("Số tiền nạp vào thẻ lớn hơn giá trị thẻ vẫn nạp tiền?", "Thông báo",
                    new ConfirmOptions() { OkButtonText = "Lưu", CancelButtonText = "Hủy" });
                if (confirmed.HasValue && confirmed.Value)
                {
                    await ExecuteAddOrUpdate();
                }
                else
                {
                    await CreateOrUpdateModal.Show();
                }
            }
            else
            {
                await ExecuteAddOrUpdate();
            }
        }

        public async Task ExecuteAddOrUpdate()
        {
            await InvokeAsync(async () =>
            {
                int id = 0;

                if (CustomerCardDepositModel.Id.HasValue && CustomerCardDepositModel.Id > 0)
                {
                    CustomerCardDepositModel.UpdatedBy = CreateOrUpdateBy;
                    var resUpdate = await _CustomerCardDepositService.UpdateAsync(input: CustomerCardDepositModel, id: CustomerCardDepositModel.Id.Value);
                    if (resUpdate.IsSuccess == true)
                    {
                        id = resUpdate.Data.Id;
                    }
                }
                else
                {
                    CustomerCardDepositModel.CreatedBy = CreateOrUpdateBy;
                    var res = await _CustomerCardDepositService.CreateAsync(input: CustomerCardDepositModel);
                    if (res.IsSuccess == true)
                    {
                        id = res.Data.Id;
                    }
                }

                //upload file
                if (AttachFile != null && id > 0)
                {
                    var resUpload = await _attachFileService.UploadDepositDocumentFile(AttachFile, id);
                    if (!resUpload.IsSuccess)
                    {
                        NotifyMessage(NotificationSeverity.Error, resUpload.Message, 2000);
                    }
                }

                HideModal();
                await GetCustomerCardDepositList();
            }, ActionType.Create, true);
        }
        public bool CheckDepositAmount()
        {
            if (CustomerCardDepositModel.DepositAmount + CustomerCardDepositModel.AmountPresent > CustomerCardDepositModel.CardValue)
            {
                return false;
            }
            return true;
        }


        public async Task DeleteCustomerCardDeposit(int id)
        {
            await InvokeAsync(async () =>
            {
                await _CustomerCardDepositService.DeleteAsync(id);
                await GetCustomerCardDepositList();
            }, ActionType.Delete, true);
        }

        public async Task ShowConfirmMessage(int id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteCustomerCardDeposit(id);
            }
        }

        public async Task ShowModal(int? id)
        {
            AttachFile = null;
            if (id == null || id.Value == 0)
            {
                CustomerCardDepositModel = new CreateUpdateCustomerCardDepositDto();
            }
            else
            {
                var res = await _CustomerCardDepositService.GetListAsync(new BaseFilterPagingDto { IntId = id.Value });
                var item = res.Data.Result.FirstOrDefault();
                CustomerCardDepositModel = item != null ? ObjectMapper.Map<CustomerCardDepositDto, CreateUpdateCustomerCardDepositDto>(item) : new CreateUpdateCustomerCardDepositDto();


            }
            await CreateOrUpdateModal.Show();
        }

        public void HideModal()
        {
            CreateOrUpdateModal.Hide();
        }
    }
}