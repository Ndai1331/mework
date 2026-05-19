using Blazorise;
using Contract;
using Contract.TheKhachHang;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Admin
{
    public partial class CardTypePage
    {
        public List<CardTypeDto> CardTypeList = new List<CardTypeDto>();
        public CreateUpdateCardTypeDto CardTypeModel = new CreateUpdateCardTypeDto();
        public int EditCardTypeId { get; set; }
        [Inject] IMessageService _messageService { get; set; }


        public Modal CreateOrUpdateModal;
        public string HeaderTitle = "Thẻ khách hàng";
        public IEnumerable<string> Claims = new List<string>();
        public Guid? CreateOrUpdateBy { get; set; }
        private BaseFilterPagingDto Filter = new BaseFilterPagingDto();
        public int DefaultPageSize { set; get; } = 20;
        public int TotalItem { set; get; } = 0;
        public bool IsLoading { get; set; } = true;
        public CardTypePage()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["CardType"];
                    CreateOrUpdateBy = await GetUserIdAsync();
                    await GetCardTypeList();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }


        public async Task GetCardTypeList(LoadDataArgs? args = null)
        {

            IsLoading = true;
            Filter.Name = null;
            Filter.No = null;
            Filter.FilterText = null;
            Filter.Description = null;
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
                        if (nameof(Filter.Name) == filter.Property)
                            Filter.Name = (string)filter.FilterValue;
                        if (nameof(Filter.No) == filter.Property)
                            Filter.No = (string)filter.FilterValue;
                        if (nameof(Filter.Description) == filter.Property)
                            Filter.Description = (string)filter.FilterValue;
                    }
                }

            }

            var result = await _cardTypeService.GetListAsync(Filter);
            await Task.Yield();

            if (result.IsSuccess == true)
            {
                CardTypeList = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;

        }

        public async Task CreateOrUpdateCardType()
        {
            await InvokeAsync(async () =>
            {
                if (CardTypeModel.Id != 0)
                {
                    CardTypeModel.UpdatedBy = CreateOrUpdateBy;
                    await _cardTypeService.UpdateAsync(input: CardTypeModel, id: CardTypeModel.Id.Value);
                }
                else
                {
                    CardTypeModel.CreatedBy = CreateOrUpdateBy;
                    await _cardTypeService.CreateAsync(input: CardTypeModel);
                }
                HideModal();
                await GetCardTypeList();
            }, ActionType.Create, true);
        }


        public async Task DeleteCardType(int id)
        {
            await InvokeAsync(async () =>
            {
                await _cardTypeService.DeleteAsync(id);
                await GetCardTypeList();
            }, ActionType.Delete, true);
        }

        public async Task ShowConfirmMessage(int id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteCardType(id);
            }
        }

        public async Task ShowModal(int? id)
        {
            if (id == null || id.Value == 0)
            {
                CardTypeModel = new CreateUpdateCardTypeDto();
            }
            else
            {
                var res = await _cardTypeService.GetListAsync(new BaseFilterPagingDto { IntId = id.Value });
                var item = res.Data.Result.FirstOrDefault();
                CardTypeModel = item != null ? ObjectMapper.Map<CardTypeDto, CreateUpdateCardTypeDto>(item) : new CreateUpdateCardTypeDto();
            }
            await CreateOrUpdateModal.Show();
        }

        public void HideModal()
        {
            CreateOrUpdateModal.Hide();
        }
    }
}