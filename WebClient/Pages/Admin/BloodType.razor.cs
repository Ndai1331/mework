using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Blazorise;
using Contract.BloodTypes;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using WebClient.LanguageResources;

namespace WebClient.Pages.Admin
{
    public partial class BloodType
    {
        public List<BloodTypeDto> BloodTypes = new List<BloodTypeDto>();
        public CreateUpdateBloodTypeDto NewBloodType = new CreateUpdateBloodTypeDto();
        public CreateUpdateBloodTypeDto EditingBloodType = new CreateUpdateBloodTypeDto();
        public Guid EditBloodTypeId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "BloodType";
        public IEnumerable<string> Claims = new List<string>();

        public BloodType()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["BloodType"];
                    await GetBloodTypes();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetBloodTypes()
        {
            BloodTypes = await _bloodTypeService.GetListAsync();
        }

        public async Task CreateBloodType()
        {
            await InvokeAsync(async () =>
            {
                await _bloodTypeService.CreateAsync(input: NewBloodType);
                HideNewModal();
                await GetBloodTypes();
            }, ActionType.Create, true);
        }

        public async Task UpdateBloodType()
        {
            await InvokeAsync(async () =>
            {
                await _bloodTypeService.UpdateAsync(EditingBloodType, EditBloodTypeId);
                HideEditModal();
                await GetBloodTypes();
            },ActionType.Update,true);
            
        }

        public async Task DeleteBloodType(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _bloodTypeService.DeleteAsync(id);
                HideEditModal();
                await GetBloodTypes();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteBloodType(id);
            }
        }

        public void ShowNewModal()
        {
            NewBloodType = new CreateUpdateBloodTypeDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(BloodTypeDto bloodType)
        {
            EditingBloodType = new CreateUpdateBloodTypeDto();
            EditingBloodType = ObjectMapper.Map<BloodTypeDto, CreateUpdateBloodTypeDto>(bloodType);
            EditBloodTypeId = bloodType.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}