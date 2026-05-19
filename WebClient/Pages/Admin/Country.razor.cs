using Blazorise;
using Contract.Countrys;
using Core.Enum;
using Microsoft.AspNetCore.Components;

namespace WebClient.Pages.Admin
{
    public partial class Country
    {
        public List<CountryDto> Countrys = new List<CountryDto>();
        public CreateUpdateCountryDto NewCountry = new CreateUpdateCountryDto();
        public CreateUpdateCountryDto EditingCountry = new CreateUpdateCountryDto();
        public Guid EditCountryId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "Country";
        public IEnumerable<string> Claims = new List<string>();

        public Country()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Country"];
                    await GetCountrys();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetCountrys()
        {
            Countrys = await _countryService.GetListAsync();
        }

        public async Task CreateCountry()
        {
            await InvokeAsync(async () =>
            {
                await _countryService.CreateAsync(input: NewCountry);
                HideNewModal();
                await GetCountrys();
            }, ActionType.Create, true);
        }

        public async Task UpdateCountry()
        {
            await InvokeAsync(async () =>
            {
                await _countryService.UpdateAsync(EditingCountry, EditCountryId);
                HideEditModal();
                await GetCountrys();
            },ActionType.Update,true);
            
        }

        public async Task DeleteCountry(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _countryService.DeleteAsync(id);
                HideEditModal();
                await GetCountrys();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteCountry(id);
            }
        }

        public void ShowNewModal()
        {
            NewCountry = new CreateUpdateCountryDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(CountryDto country)
        {
            EditingCountry = new CreateUpdateCountryDto();
            EditingCountry = ObjectMapper.Map<CountryDto, CreateUpdateCountryDto>(country);
            EditCountryId = country.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}