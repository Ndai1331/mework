using Blazorise;
using Contract.Countrys;
using Contract.Provinces;
using Core.Enum;
using Microsoft.AspNetCore.Components;

namespace WebClient.Pages.Admin
{
    public partial class Province
    {
        public List<ProvinceDto> Provinces = new List<ProvinceDto>();
        public List<CountryDto> Countrys = new List<CountryDto>();
        public CreateUpdateProvinceDto NewProvince = new CreateUpdateProvinceDto();
        public CreateUpdateProvinceDto EditingProvince = new CreateUpdateProvinceDto();
        public Guid EditProvinceId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }

        public string SelectedCountryCode { set; get; }
        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "Province";
        public IEnumerable<string> Claims = new List<string>();

        public Province()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Province"];
                    await GetProvinces();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetProvinces()
        {
            Provinces = await _provinceService.GetListAsync();
            Countrys = await _countryService.GetListAsync();
        }

        public async Task CreateProvince()
        {
            await InvokeAsync(async () =>
            {
                NewProvince.CountryCode = SelectedCountryCode;
                await _provinceService.CreateAsync(input: NewProvince);
                HideNewModal();
                await GetProvinces();
            }, ActionType.Create, true);
        }

        public async Task UpdateProvince()
        {
            await InvokeAsync(async () =>
            {
                EditingProvince.CountryCode = SelectedCountryCode;
                await _provinceService.UpdateAsync(EditingProvince, EditProvinceId);
                HideEditModal();
                await GetProvinces();
            },ActionType.Update,true);
            
        }

        public async Task DeleteProvince(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _provinceService.DeleteAsync(id);
                HideEditModal();
                await GetProvinces();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteProvince(id);
            }
        }

        public void ShowNewModal()
        {
            SelectedCountryCode = string.Empty;
            NewProvince = new CreateUpdateProvinceDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(ProvinceDto province)
        {
            SelectedCountryCode = string.Empty;
            EditingProvince = new CreateUpdateProvinceDto();
            EditingProvince = ObjectMapper.Map<ProvinceDto, CreateUpdateProvinceDto>(province);
            EditProvinceId = province.Id;
            SelectedCountryCode = EditingProvince.CountryCode;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
    }
}