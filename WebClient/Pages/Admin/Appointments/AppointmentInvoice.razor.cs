using Contract.AppConfigs;
using Contract.Appointments;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Setting;

namespace WebClient.Pages.Admin.Appointments
{
    public partial class AppointmentInvoice
    {
        public bool IsLoading { get; set; } = true;
        public AppointmentDto Appointment { get; set; } = new AppointmentDto();
        public AppConfigDto AppConfig { get; set; } = new AppConfigDto();

        [Parameter]
        public string Id { get; set; }
    
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InitInvoice();
                IsLoading = false;
                StateHasChanged();
                await PrintMe();
            }
        }

        public async Task InitInvoice()
        {
            if (!string.IsNullOrEmpty(Id))
            {

                var result = await _appointmentService.GetByIdAsync(Guid.Parse(Id));
                if (result.IsSuccess)
                {
                    Appointment = result.Data;
                    AppConfig = await _appConfigService.GetAppliedConfigAsync();
                }
            }
        }

        private async Task PrintMe()=> await jsRuntime.InvokeVoidAsync("window.print");
    }
}