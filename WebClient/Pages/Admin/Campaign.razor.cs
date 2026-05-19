using Blazorise;
using Contract.Campaigns;
using Contract.Districts;
using Contract.Firebases;
using Contract.Genders;
using Contract.Identity.RoleManager;
using Contract.Identity.UserManager;
using Contract.NotificationTemplates;
using Contract.Provinces;
using Core.Enum;
using Newtonsoft.Json;
using Radzen;
using System.Net;
using System.Net.WebSockets;
using WebClient.Helper;

namespace WebClient.Pages.Admin
{
    public partial class Campaign
    {
        public List<UserDto> Users = new List<UserDto>();
        public List<RoleDto> Roles = new List<RoleDto>();
        public List<NotificationTemplateDto> NotificationTemplates = new List<NotificationTemplateDto>();
        public PushNotificationDto PushNotificationDto = new PushNotificationDto();
        public Modal SendNotificationModal;
        public Guid SendNotificationSelectedRole { set; get; }
        public List<DistrictDto> Districts { get; set; } = new List<DistrictDto>();
        public List<ProvinceDto> Provinces { get; set; } = new List<ProvinceDto>();
        public List<GenderDto> Genders { get; set; } = new List<GenderDto>();
        public List<GenderDto> PushNotificationTypes { get; set; } = new List<GenderDto>();
        public int? SelectedGender;
        public List<Guid>? SelectedRoleIds;
        public int? SelectedPushNotificationType;
        public NotificationTemplateDto? SelectedNotificationTemplate;

        public UserFilterPagingModel Filter { set; get; } = new UserFilterPagingModel()
        {
            Skip = 0,
            Take = 10,
            RoleIds = null,
            Phones = null,
            ProvinceId = null,
            DistrictId = null,
            Gender = null,
            DobFrom = null,
            DobTo = null,
            FilterText = string.Empty
        };

        public string HeaderTitle = "Campaigns";

        public Campaign()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Campaign"];
                    await Init();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }
        public async Task Init()
        {
            await GetUserByFilters();
            await GetNotificationTemplates();
            Genders = ((Gender[])Enum.GetValues(typeof(Gender))).Select(c => new GenderDto() { Value = (int)c, Text = c.ToString() }).ToList();
            PushNotificationTypes = ((PushNotificationType[])Enum.GetValues(typeof(PushNotificationType))).Select(c => new GenderDto() { Value = (int)c, Text = c.ToString() }).ToList();
            Roles = await _roleManagerService.GetListAsync();
            GetProvinces();
        }

        public async Task GetNotificationTemplates()
        {
            var result = await _notificationTemplateService.GetListAsync();

            if (result.IsSuccess == true)
                NotificationTemplates = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task GetUserByFilters()
        {
            var result = await _userManagerService.GetListByFilterAsync(Filter);

            if (result.IsSuccess)
            {
                Users = result.Data;
            }
        }

        public async Task GetProvinces()
        {
            Provinces = await _provinceService.GetListAsync();
        }
        public async Task GetDistricts()
        {
            if (Filter.ProvinceId != null)
            {
                Districts = await _districtService.GetListAsync(Filter.ProvinceId.Value);
            }
        }
        public void HideNewModal()
        {
            SendNotificationModal.Hide();
        }
        public void ShowModalSendNotification()
        {
            SendNotificationModal.Show();
        }
        public async Task OnSendNotification()
        {
            if (SelectedPushNotificationType.HasValue)
            {
                var send = await _firebaseService.PushNotificationAsync(new Contract.Firebases.PushNotificationDto()
                {
                    FilterUser = Filter,
                    TemplateId = PushNotificationDto.TemplateId,
                    Type = Core.Enum.NotificationType.Unknown,
                    PushNotificationType = (PushNotificationType)SelectedPushNotificationType.Value,
                    Title = PushNotificationDto.Title,
                    Content = PushNotificationDto.Content,
                    DocumentFileId = null,
                    DestinationCode = null,
                    Status = false,
                    SentDate = DateTime.Now,
                });

                if (send.IsSuccess)
                {
                    SendNotificationModal.Hide();
                }
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, "Push Notification Type required", 2000);
            }

        }

        public async Task OnSearchUser()
        {
            Filter = new UserFilterPagingModel()
            {
                Skip = 0,
                Take = 10,
                RoleIds = SelectedRoleIds,
                ProvinceId = Filter.ProvinceId != null && Filter.ProvinceId != Guid.NewGuid() ? Filter.ProvinceId : null,
                DistrictId = Filter.DistrictId != null && Filter.DistrictId != Guid.NewGuid() ? Filter.DistrictId : null,
                Gender = SelectedGender.HasValue ? (Gender)Enum.Parse(typeof(Gender), SelectedGender.Value.ToString()) : null,
                DobFrom = Filter.DobFrom,
                DobTo = Filter.DobTo,
                FilterText = Filter.FilterText
            };

            await GetUserByFilters();
        }
        public void OnChangeSelectedTemplate()
        {
            var template = PushNotificationDto.TemplateId.HasValue ? NotificationTemplates.FirstOrDefault(x => x.Id == PushNotificationDto.TemplateId) : null;
            if (template != null)
            {
                PushNotificationDto.Title = template.Title;
                PushNotificationDto.Content = template.Description;
            }
        }
    }
}