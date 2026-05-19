using Blazorise;
using Contract.BMIs;
using Core.Enum;
using Microsoft.AspNetCore.Components;

namespace WebClient.Pages.Admin
{
    public partial class BMI
    {
        public List<BMIDto> BMIs = new List<BMIDto>();
        public CreateUpdateBMIDto NewBMI = new CreateUpdateBMIDto();
        public CreateUpdateBMIDto EditingBMI = new CreateUpdateBMIDto();
        public Guid EditBMIId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "BMI";
        public IEnumerable<string> Claims = new List<string>();

        public BMI()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["BMI"];
                    await GetBMIs();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetBMIs()
        {
            BMIs = await _bmiService.GetListAsync();
        }

        public async Task CreateBMI()
        {
            await InvokeAsync(async () =>
            {
                await _bmiService.CreateAsync(input: NewBMI);
                HideNewModal();
                await GetBMIs();
            }, ActionType.Create, true);
        }

        public async Task UpdateBMI()
        {
            await InvokeAsync(async () =>
            {
                await _bmiService.UpdateAsync(EditingBMI, EditBMIId);
                HideEditModal();
                await GetBMIs();
            },ActionType.Update,true);
        }

        public async Task DeleteBMI(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _bmiService.DeleteAsync(id);
                HideEditModal();
                await GetBMIs();
            },ActionType.Delete,true);
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteBMI(id);
            }
        }

        public void ShowNewModal()
        {
            NewBMI = new CreateUpdateBMIDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(BMIDto bmi)
        {
            EditingBMI = new CreateUpdateBMIDto();
            EditingBMI = ObjectMapper.Map<BMIDto, CreateUpdateBMIDto>(bmi);
            EditBMIId = bmi.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}