using Blazorise;
using Contract.BloodPressures;
using Core.Enum;
using Microsoft.AspNetCore.Components;

namespace WebClient.Pages.Admin
{
    public partial class BloodPressure
    {
        public List<BloodPressureDto> BloodPressures = new List<BloodPressureDto>();
        public CreateUpdateBloodPressureDto NewBloodPressure = new CreateUpdateBloodPressureDto();
        public CreateUpdateBloodPressureDto EditingBloodPressure = new CreateUpdateBloodPressureDto();
        public Guid EditBloodPressureId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "Blood Pressure";
        public IEnumerable<string> Claims = new List<string>();

        public BloodPressure()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["BloodPressure"];
                    await GetBloodPressures();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetBloodPressures()
        {
            BloodPressures = await _bloodPressureService.GetListAsync();
        }

        public async Task CreateBloodPressure()
        {
            await InvokeAsync(async () =>
            {
                await _bloodPressureService.CreateAsync(input: NewBloodPressure);
                HideNewModal();
                await GetBloodPressures();
            }, ActionType.Create, true);
        }

        public async Task UpdateBloodPressure()
        {
            await InvokeAsync(async () =>
            {
                await _bloodPressureService.UpdateAsync(EditingBloodPressure, EditBloodPressureId);
                HideEditModal();
                await GetBloodPressures();
            },ActionType.Update,true);
        }

        public async Task DeleteBloodPressure(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _bloodPressureService.DeleteAsync(id);
                HideEditModal();
                await GetBloodPressures();
            },ActionType.Delete,true);
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteBloodPressure(id);
            }
        }

        public void ShowNewModal()
        {
            NewBloodPressure = new CreateUpdateBloodPressureDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(BloodPressureDto bloodPressure)
        {
            EditingBloodPressure = new CreateUpdateBloodPressureDto();
            EditingBloodPressure = ObjectMapper.Map<BloodPressureDto, CreateUpdateBloodPressureDto>(bloodPressure);
            EditBloodPressureId = bloodPressure.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}