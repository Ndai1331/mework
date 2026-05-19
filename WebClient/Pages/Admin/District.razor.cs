using Blazorise;
using Contract.Districts;
using Contract.Identity.UserManager;
using Contract.Positions;
using Contract.Provinces;
using Core.Enum;
using Microsoft.AspNetCore.Components;

namespace WebClient.Pages.Admin
{
    public partial class District
    {
        public List<DistrictDto> Districts = new List<DistrictDto>();
        public CreateUpdateDistrictDto NewDistrict = new CreateUpdateDistrictDto();
        public CreateUpdateDistrictDto EditingDistrict = new CreateUpdateDistrictDto();
        public Guid EditDistrictId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }
        public List<ProvinceDto> Provinces { get; set; } = new List<ProvinceDto>();
        public Guid? SelectedProvinceId { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "District";
        public IEnumerable<string> Claims = new List<string>();

        public District()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["District"];
                    await GetDistricts();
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
            Districts = await _districtService.GetListAsync((Guid?)null);
        }

        public async Task CreateDistrict()
        {
            await InvokeAsync(async () =>
            {
                NewDistrict.ProvinceId = SelectedProvinceId;
                await _districtService.CreateAsync(input: NewDistrict);
                HideNewModal();
                await GetDistricts();
            }, ActionType.Create, true);
        }

        public async Task UpdateDistrict()
        {
            await InvokeAsync(async () =>
            {
                EditingDistrict.ProvinceId = SelectedProvinceId;
                await _districtService.UpdateAsync(EditingDistrict, EditDistrictId);
                HideEditModal();
                await GetDistricts();
            },ActionType.Update,true);
            
        }

        public async Task DeleteDistrict(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _districtService.DeleteAsync(id);
                HideEditModal();
                await GetDistricts();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteDistrict(id);
            }
        }
        public void ShowNewModal()
        {
            SelectedProvinceId = null;
            NewDistrict = new CreateUpdateDistrictDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(DistrictDto District)
        {
            SelectedProvinceId = null;
            EditingDistrict = new CreateUpdateDistrictDto();
            EditingDistrict = ObjectMapper.Map<DistrictDto, CreateUpdateDistrictDto>(District);
            EditDistrictId = District.Id;
            SelectedProvinceId = District.ProvinceId;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}