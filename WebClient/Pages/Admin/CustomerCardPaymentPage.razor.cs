using Blazorise;
using Contract;
using Contract.TheKhachHang;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using Microsoft.JSInterop;
using BlazorDateRangePicker;

namespace WebClient.Pages.Admin
{
    public partial class CustomerCardPaymentPage
    {
        public List<CustomerCardPaymentDto> CustomerCardPaymentList = new List<CustomerCardPaymentDto>();
        public CreateUpdateCustomerCardPaymentDto CustomerCardPaymentModel = new CreateUpdateCustomerCardPaymentDto();
        [Inject] IMessageService _messageService { get; set; }
        public string UserCode { set; get; } = string.Empty;

        public Modal CreateOrUpdateModal;
        public string HeaderTitle = "Danh sách thanh toán tiền dịch vụ";
        public Guid? CreateOrUpdateBy { get; set; }
        private BaseFilterPagingDto Filter = new BaseFilterPagingDto();
        public int DefaultPageSize { set; get; } = 20;
        public int TotalItem { set; get; } = 0;
        public bool IsLoading { get; set; } = true;
        public List<CustomerCardDto> CustomerCards { get; set; } = new List<CustomerCardDto>();
        public Dictionary<string, DateRange> DateRanges { get; set; } = new Dictionary<string, DateRange>();
        public (DateTimeOffset? StartDay, DateTimeOffset? EndDay) Timeline = (null, null);
        public IBrowserFile? AttachFile { get; set; }
        public DateTime FromDate { get; set; } = DateTime.Now.AddDays(-30);
        public DateTime ToDate { get; set; } = DateTime.Now;
        public CustomerCardPaymentPage()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {

                    (DateRanges, Timeline.StartDay, Timeline.EndDay) = await GetDateRangePickersWithDefault();

                    HeaderTitle = L["CustomerCardPayment"];
                    CreateOrUpdateBy = await GetUserIdAsync();
                    await GetCustomerCards(null);
                    await GetCustomerCardPaymentList();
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
            if (CustomerCardPaymentModel.CustomerCardId.HasValue)
            {
                var customerCard = CustomerCards.FirstOrDefault(x => x.Id == CustomerCardPaymentModel.CustomerCardId);
                CustomerCardPaymentModel.AmountPresent = customerCard?.Balance ?? 0;
                CustomerCardPaymentModel.CompanyContractNo = customerCard?.CompanyContractNo;
                CustomerCardPaymentModel.CompanyName = customerCard?.NameCompany;
                StateHasChanged();
            }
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
                    CustomerCardPaymentModel.CustomerCardId = CustomerCards.FirstOrDefault()?.Id;
                    CustomerCardPaymentModel.AmountPresent = CustomerCards.FirstOrDefault()?.Balance ?? 0;
                    StateHasChanged();
                }
                else
                {
                    CustomerCardPaymentModel.CustomerCardId = null;
                    CustomerCardPaymentModel.AmountPresent = 0;
                    NotifyMessage(NotificationSeverity.Error, "Không tìm thấy thẻ khách hàng nào", 2000);
                    StateHasChanged();
                }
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

        public async Task GetCustomerCardPaymentList(LoadDataArgs? args = null)
        {

            IsLoading = true;
            Filter = new BaseFilterPagingDto();
            Filter.FromDate = FromDate;
            Filter.ToDate = ToDate;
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
                        if (nameof(Filter.CashierName) == filter.Property)
                            Filter.CashierName = (string)filter.FilterValue;
                        if (nameof(Filter.Description) == filter.Property)
                            Filter.Description = (string)filter.FilterValue;
                    }
                }

            }

            var result = await _customerCardPaymentService.GetListAsync(Filter);
            await Task.Yield();

            if (result.IsSuccess == true)
            {
                CustomerCardPaymentList = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;
            StateHasChanged();
        }

        public async Task CreateOrUpdateCustomerCardPayment()
        {
            if (!CheckBalanceAmount())
            {
                await CreateOrUpdateModal.Hide();

                var confirmed = await DialogService.Alert("Số tiền thanh toán lớn hơn số tiền hiện có trong thẻ", "Thông báo",
                    new AlertOptions() { OkButtonText = "Đóng" });
                if (confirmed.HasValue && confirmed.Value)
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

                 if (CustomerCardPaymentModel.Id.HasValue && CustomerCardPaymentModel.Id > 0)
                 {
                     CustomerCardPaymentModel.UpdatedBy = CreateOrUpdateBy;
                     var resUpdate = await _customerCardPaymentService.UpdateAsync(input: CustomerCardPaymentModel, id: CustomerCardPaymentModel.Id.Value);
                     if (resUpdate.IsSuccess == true)
                     {
                         id = resUpdate.Data.Id;
                     }
                 }
                 else
                 {
                     CustomerCardPaymentModel.CreatedBy = CreateOrUpdateBy;
                     var res = await _customerCardPaymentService.CreateAsync(input: CustomerCardPaymentModel);
                     if (res.IsSuccess == true)
                     {
                         id = res.Data.Id;
                     }
                 }

                 //upload file
                 if (AttachFile != null && id > 0)
                 {
                     var resUpload = await _attachFileService.UploadPaymentDocumentFile(AttachFile, id);
                     if (!resUpload.IsSuccess)
                     {
                         NotifyMessage(NotificationSeverity.Error, resUpload.Message, 2000);
                     }
                 }

                 HideModal();
                 await GetCustomerCardPaymentList();
             }, ActionType.Create, true);
        }
        public bool CheckBalanceAmount()
        {
            if (CustomerCardPaymentModel.AmountPresent - CustomerCardPaymentModel.PaymentAmount < 0)
            {
                return false;
            }
            return true;
        }

        public void OnPaymentAmountChange(decimal value)
        {
            CustomerCardPaymentModel.PaymentAmount = value;
            CustomerCardPaymentModel.CardBalanceAmount = CustomerCardPaymentModel.AmountPresent - CustomerCardPaymentModel.PaymentAmount;
            StateHasChanged();
        }
        public void OnInputPaymentAmountChange(decimal value)
        {
            CustomerCardPaymentModel.PaymentAmount = value;
            CustomerCardPaymentModel.CardBalanceAmount = CustomerCardPaymentModel.AmountPresent - CustomerCardPaymentModel.PaymentAmount;
            StateHasChanged();
        }
        public async Task DeleteCustomerCardPayment(int id)
        {
            await InvokeAsync(async () =>
            {
                await _customerCardPaymentService.DeleteAsync(id);
                await GetCustomerCardPaymentList();
            }, ActionType.Delete, true);
        }

        public async Task ShowConfirmMessage(int id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteCustomerCardPayment(id);
            }
        }

        public async Task ShowModal(int? id)
        {
            AttachFile = null;
            if (id == null || id.Value == 0)
            {
                CustomerCardPaymentModel = new CreateUpdateCustomerCardPaymentDto();
            }
            else
            {
                var res = await _customerCardPaymentService.GetListAsync(new BaseFilterPagingDto { IntId = id.Value });
                var item = res.Data.Result.FirstOrDefault();
                CustomerCardPaymentModel = item != null ? ObjectMapper.Map<CustomerCardPaymentDto, CreateUpdateCustomerCardPaymentDto>(item) : new CreateUpdateCustomerCardPaymentDto();


            }
            await CreateOrUpdateModal.Show();
        }

        public void HideModal()
        {
            CreateOrUpdateModal.Hide();
        }



        async Task ExportToExcel()
        {
            try
            {
                IsLoading = true;
                FilterByDateTimeDto filter = new FilterByDateTimeDto()
                {
                    FromDate = FromDate,
                    ToDate = ToDate,
                };
                var result = await _customerCardPaymentService.ExportExcel(filter);

                if (result.IsSuccess)
                {
                    var fileName = $"thu_chi_thanh_toan_the_khach_hang_{DateTime.Now.ToString("yyyy_MM_dd")}.xlsx";

                    await JS.InvokeVoidAsync("saveAsFile", fileName, Convert.ToBase64String(result.Data));
                }
                else
                    NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

                IsLoading = false;
            }
            catch
            {
                IsLoading = false;
            }
        }

        public async Task OnChangedDate()
        {
            DateTimeOffset? startDay = new Nullable<DateTimeOffset>();
            DateTimeOffset? endDay = new Nullable<DateTimeOffset>();

            (startDay, endDay) = GetDateTimeFromOffSet(Timeline.StartDay ?? DateTime.Now.AddDays(-30), Timeline.EndDay ?? DateTime.Now);
            if (startDay.HasValue && endDay.HasValue)
            {
                FromDate = startDay.Value.DateTime;
                ToDate = endDay.Value.DateTime;
                await GetCustomerCardPaymentList();
            }
        }
    }
}