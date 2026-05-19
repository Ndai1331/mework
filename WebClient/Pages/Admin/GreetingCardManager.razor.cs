using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Blazorise;
using Core.Enum;
using Domain.GreetingCards;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class GreetingCardManager
    {
        public List<GreetingCard> GreetingCards = new List<GreetingCard>();
        public GreetingCard NewCard { get; set; } = new GreetingCard();
        public GreetingCard EditingCard { get; set;}= new GreetingCard();
        public Guid EditingCardId { get; set; }
        [Inject] IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        private IBrowserFile AvatarFile { get; set; }


        public string HeaderTitle = "Greeting Card";


        public GreetingCardManager()
        {
        }


        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["GreetingCard"];
                    await GetGreetingCards();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        
        public async Task GetGreetingCards()
        {
            GreetingCards = await _greetingCardService.GetListAsync();
        }
        

        public async Task CreateGreetingCard()
        {
            await InvokeAsync(async () =>
            {
                if (AvatarFile != null)
                {
                  var result = await  _uploadService
                        .UploadGreetingCard(AvatarFile);
                  NewCard.URL = result.URL;
                }
                
                await _greetingCardService.CreateAsync(input: NewCard);
                HideNewModal();
                await GetGreetingCards();
            }, ActionType.Create, true);
        }

        public async Task UpdateGreetingCard()
        {
            await InvokeAsync(async () =>
            {
                
                if (AvatarFile != null)
                {
                    var result = await  _uploadService
                        .UploadGreetingCard(AvatarFile);
                    EditingCard.URL = result.URL;
                }
                
                
                await _greetingCardService.UpdateAsync(EditingCard);
                HideEditModal();
                await GetGreetingCards();
            }, ActionType.Update, true);
        }

        public async Task DeleteGreetingCard(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _greetingCardService.DeleteAsync(id);
                HideEditModal();
                await GetGreetingCards();
            }, ActionType.Delete, true);
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteGreetingCard(id);
            }
        }

        public void ShowNewModal()
        {
            NewCard = new GreetingCard();
            AvatarFile = null;
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(GreetingCard unitTypeDto)
        {
            EditingCard = new GreetingCard();
            AvatarFile = null;
            EditingCard = ObjectMapper.Map<GreetingCard, GreetingCard>(unitTypeDto);
            EditingCardId = unitTypeDto.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
        
        private async void UploadFiles(IBrowserFile file)
        {
            await InvokeAsync(async () =>
            {
                AvatarFile = null;
                if (file.Size > BlazorSetting.Avatar_LENGTH_LIMIT)
                {
                    throw new FailedOperation(@L["FileSoBig"]);
                }

                AvatarFile = file;
            }, ActionType.UploadFile);



        }
    }
}