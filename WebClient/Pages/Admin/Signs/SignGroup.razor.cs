using Blazorise;
using Contract.Appointments;
using Contract.BloodPressures;
using Contract.Services;
using Contract.Signs.SignGroups;
using Contract.Specialties;
using Core.Enum;
using Domain.BloodPressures;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using Radzen;
using WebClient;
using WebClient.Exceptions;
using WebClient.Pages;
using WebClient.Pages.Admin;
using WebClient.Pages.Admin.Signs;

namespace WebClient.Pages.Admin.Signs
{
    public partial class SignGroup
    {
        public string HeaderTitle;

        public List<SignGroupDto> SignGroupList { get; set; } = new List<SignGroupDto>();
        public CreateUpdateSignGroupDto CreateUpdateSignGroup { get; set; } = new CreateUpdateSignGroupDto();
        public int? SelectedSignGroupId { get; set; }
        public bool IsLoading { get; set; } = true;
        public Modal CreateOrUpdateModal;
        public string CreateUpdateTitle { get; set; } = "Create Sign Group";

        [Inject] IMessageService _messageService { get; set; }

        public Guid? CurUserId { get; set; }

        public SignGroup()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["SignGroup"];
                    IsLoading = false;

                    CurUserId = await GetUserIdAsync();
                    await GetSignGroups();

                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }

        async Task GetSignGroups()
        {
            SignGroupList = await _signGroupService.GetAllAsync();
        }

        public async Task ShowCreateOrUpdateModal(int? id = null)
        {
            SelectedSignGroupId = id;
            CreateUpdateSignGroup = new CreateUpdateSignGroupDto();
            CreateUpdateTitle = $"{L["Create"]} {L["SignGroup"]}";
            if (id.HasValue)
            {
                var signGroup = await _signGroupService.GetByIdAsync(id.Value);

                if (signGroup == null)
                    throw new FailedOperation(L["DataNotFound"]);

                CreateUpdateSignGroup = ObjectMapper.Map<SignGroupDto, CreateUpdateSignGroupDto>(signGroup);
                CreateUpdateTitle = $"{L["Update"]} {L["SignGroup"]}";
            }

            CreateUpdateSignGroup.CreatedBy = CurUserId;
            CreateUpdateSignGroup.ModifiedBy = CurUserId;

            StateHasChanged();
            CreateOrUpdateModal.Show();
        }

        public void HideCreateOrUpdateModal()
        {
            CreateOrUpdateModal.Hide();
        }

        public async Task OnCreateUpdateSignGroup()
        {
            if (SelectedSignGroupId.HasValue)
            {
                await InvokeAsync(async () =>
                {
                    await _signGroupService.UpdateAsync(CreateUpdateSignGroup, SelectedSignGroupId.Value);
                    HideCreateOrUpdateModal();
                    await GetSignGroups();
                }, ActionType.Update, true);
            }
            else
            {
                await InvokeAsync(async () =>
                {
                    await _signGroupService.CreateAsync(CreateUpdateSignGroup);
                    HideCreateOrUpdateModal();
                    await GetSignGroups();
                }, ActionType.Create, true);
            }
        }

        public async Task ShowConfirmMessage(int id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteSignGroup(id);
            }
        }

        public async Task DeleteSignGroup(int id)
        {
            await InvokeAsync(async () =>
            {
                await _signGroupService.DeleteAsync(id);
                HideCreateOrUpdateModal();
                await GetSignGroups();
            }, ActionType.Delete, true);
        }
    }
}