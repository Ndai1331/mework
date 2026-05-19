using Blazorise;
using Contract.DoctorInfos;
using Contract.Services;
using Contract.Specialties;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Admin.DoctorInfos
{
    public partial class DoctorInfo
    {
        public List<DoctorInfoWithNavigationDto> DoctorInfos = new List<DoctorInfoWithNavigationDto>();
        public List<SpecialtyDto> Specialties { get; set; } = new List<SpecialtyDto>();
        public List<ServiceDto> Services { get; set; } = new List<ServiceDto>();

        public string HeaderTitle = "Doctor Info";

        public bool IsLoading { get; set; } = true;

        [Inject] IMessageService _messageService { get; set; }

        public DoctorInfo()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["DoctorInfo"];
                    await GetDoctorInfos();
                    await GetSpecialties();
                    await GetServices();
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetDoctorInfos()
        {
            DoctorInfos = await _doctorInfoService.GetListWithNavigationProperties();
        }

        public async Task GetSpecialties()
        {
            Specialties = await _specialtyService.GetListAsync();
        }

        public async Task GetServices()
        {
            var result = await _serviceService.GetListAsync();

            if (result.IsSuccess)
                Services = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }

        public async Task DeleteUser(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _userManagerService.DeleteAsync(id);
                await GetDoctorInfos();
            }, ActionType.Delete, true);
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteUser(id);
            }
        }

        async Task GoToCreateEditPage(Guid? id = null)
        {
            _navigationManager.NavigateTo(id != null ? $"/doctor-infos/detail/{id}" : "/doctor-infos/detail");
        }
    }
}