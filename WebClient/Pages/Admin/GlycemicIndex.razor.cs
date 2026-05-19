using Blazorise;
using Contract.GlycemicIndexs;
using Core.Enum;
using Microsoft.AspNetCore.Components;

namespace WebClient.Pages.Admin
{
    public partial class GlycemicIndex
    {
        public List<GlycemicIndexDto> GlycemicIndexs = new List<GlycemicIndexDto>();
        public CreateUpdateGlycemicIndexDto NewGlycemicIndex = new CreateUpdateGlycemicIndexDto();
        public CreateUpdateGlycemicIndexDto EditingGlycemicIndex = new CreateUpdateGlycemicIndexDto();
        public Guid EditGlycemicIndexId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "GlycemicIndex";
        public IEnumerable<string> Claims = new List<string>();

        public GlycemicIndex()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["GlycemicIndex"];
                    await GetGlycemicIndexs();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetGlycemicIndexs()
        {
            GlycemicIndexs = await _glycemicIndexService.GetListAsync();
        }

        public async Task CreateGlycemicIndex()
        {
            await InvokeAsync(async () =>
            {
                await _glycemicIndexService.CreateAsync(input: NewGlycemicIndex);
                HideNewModal();
                await GetGlycemicIndexs();
            }, ActionType.Create, true);
        }

        public async Task UpdateGlycemicIndex()
        {
            await InvokeAsync(async () =>
            {
                await _glycemicIndexService.UpdateAsync(EditingGlycemicIndex, EditGlycemicIndexId);
                HideEditModal();
                await GetGlycemicIndexs();
            },ActionType.Update,true);
        }

        public async Task DeleteGlycemicIndex(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _glycemicIndexService.DeleteAsync(id);
                HideEditModal();
                await GetGlycemicIndexs();
            },ActionType.Delete,true);
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteGlycemicIndex(id);
            }
        }

        public void ShowNewModal()
        {
            NewGlycemicIndex = new CreateUpdateGlycemicIndexDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(GlycemicIndexDto glycemicIndex)
        {
            EditingGlycemicIndex = new CreateUpdateGlycemicIndexDto();
            EditingGlycemicIndex = ObjectMapper.Map<GlycemicIndexDto, CreateUpdateGlycemicIndexDto>(glycemicIndex);
            EditGlycemicIndexId = glycemicIndex.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}