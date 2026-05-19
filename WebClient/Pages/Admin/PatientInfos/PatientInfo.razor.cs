using Blazorise;
using Contract.Identity.UserManager;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace WebClient.Pages.Admin.PatientInfos
{
    public partial class PatientInfo
	{
        public List<UserDto> Patients = new List<UserDto>();

        [Inject]  IMessageService _messageService { get; set; }

        public string HeaderTitle = "Patient Info";

        public Guid? CurrentUserId { get; set; }
        public bool IsLoading { get; set; } = true;
        public bool IsPageLoading { get; set; } = true;

		public PatientInfo()
        {
        }

        protected async override Task OnInitializedAsync()
        {
            IsPageLoading = true;

            var authstate = await GetAuthenticationStateAsync.GetAuthenticationStateAsync();
            var user = authstate.User;

            CurrentUserId = Guid.TryParse(user.Claims.FirstOrDefault(x => x.Type.EndsWith("primarysid"))?.Value ?? string.Empty, out Guid loginUser) ? loginUser : null;

            IsPageLoading = false;
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    IsLoading = true;

                    HeaderTitle = L["PatientInfo"];
                    await GetPatients();

					IsLoading = false;
                    StateHasChanged();
				}, ActionType.LoadData, false);
            }
        }

        public async Task GetPatients()
        {
            UserFilterPagingModel model = new UserFilterPagingModel()
            {
                Take = 0,
                CreatedBy = CurrentUserId,
                RoleName = RoleClaimEnum.PATIENT.ToString()
            };

            var result = await _patientService.GetListByRoles(model);

            if (result.IsSuccess == true)
                Patients = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task DeletePatient(Guid id)
		{
            IsPageLoading = true;

			await InvokeAsync(async () =>
			{
                await _patientService.DeleteAsync(id);
				await GetPatients();
            }, ActionType.Delete, true);

            await Task.Yield();
            IsPageLoading = false;
		}


		public async Task ShowConfirmMessage(Guid id)
		{
			if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
			{
				await DeletePatient(id);
			}
		}

        public void GoToCreatePage()
        {
            IsPageLoading = true;
            _navigationManager.NavigateTo($"/patients/create");
        }

        public void GoToUpdatePage(Guid id)
        {
            IsPageLoading = true;
            _navigationManager.NavigateTo($"/patients/{id}");
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }
    }
}