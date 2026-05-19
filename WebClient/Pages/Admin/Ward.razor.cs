using Blazorise;
using Contract.Wards;
using Contract.Identity.UserManager;
using Contract.Positions;
using Contract.Districts;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Contract.Provinces;

namespace WebClient.Pages.Admin
{
    public partial class Ward
    {
        public List<WardDto> Wards = new List<WardDto>();
        public CreateUpdateWardDto NewWard = new CreateUpdateWardDto();
        public CreateUpdateWardDto EditingWard = new CreateUpdateWardDto();
        public Guid EditWardId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }
        public List<DistrictDto> Districts { get; set; } = new List<DistrictDto>();
        public List<ProvinceDto> Provinces { get; set; } = new List<ProvinceDto>();
        public Guid? SelectedProvinceId { get; set; }
        public Guid? SelectedDistrictId { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "Ward";
        public IEnumerable<string> Claims = new List<string>();

        public Ward()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Ward"];
                    await GetWards();
                    //await GetDistricts();
                    await GetProvinces();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }
        public async Task GetProvinces()
        {
            Provinces = await _provinceService.GetListAsync();
        }
        public async Task GetDistricts()
        {
            if(SelectedProvinceId != null)
            {
                Districts = await _districtService.GetListAsync(SelectedProvinceId.Value);
            }
        }

        public async Task GetWards()
        {
            Wards = await _wardService.GetListAsync();
        }

        public async Task CreateWard()
        {
            await InvokeAsync(async () =>
            {
                NewWard.DistrictId = SelectedDistrictId;
                await _wardService.CreateAsync(input: NewWard);
                HideNewModal();
                await GetWards();
            }, ActionType.Create, true);
        }

        public async Task UpdateWard()
        {
            await InvokeAsync(async () =>
            {
                EditingWard.DistrictId = SelectedDistrictId;
                await _wardService.UpdateAsync(EditingWard, EditWardId);
                HideEditModal();
                await GetWards();
            },ActionType.Update,true);
            
        }

        public async Task DeleteWard(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _wardService.DeleteAsync(id);
                HideEditModal();
                await GetWards();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteWard(id);
            }
        }
        public void ShowNewModal()
        {
            SelectedProvinceId = null;
            SelectedDistrictId = null;
            NewWard = new CreateUpdateWardDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(WardDto Ward)
        {
            SelectedProvinceId = null;
            SelectedDistrictId = null;
            EditingWard = new CreateUpdateWardDto();
            EditingWard = ObjectMapper.Map<WardDto, CreateUpdateWardDto>(Ward);
            EditWardId = Ward.Id;
            SelectedProvinceId = Ward.ProvinceId;
            Task.Run(async () => await GetDistricts());
            
            SelectedDistrictId = Ward.DistrictId;


            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}