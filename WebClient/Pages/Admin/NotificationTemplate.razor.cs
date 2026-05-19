using Blazorise;
using Contract;
using Contract.NotificationTemplates;
using Contract.Posts;
using Contract.Services;
using Core.Enum;
using Core.Extension;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using System.Linq.Dynamic.Core;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class NotificationTemplate
    {
        public List<NotificationTemplateDto> NotificationTemplates = new List<NotificationTemplateDto>();
        public CreateUpdateNotificationTemplateDto CreateUpdateNotificationTemplate = new CreateUpdateNotificationTemplateDto();

        public List<PostDto> Posts = new List<PostDto>();
        public List<ServiceDto> Services = new List<ServiceDto>();

        public Guid EditNotificationTemplateId { get; set; }
        public Guid? CurrentUserId { get; set; }
        [Inject]  IMessageService _messageService { get; set; }

        public Modal CreateUpdateModal;
        public string HeaderTitle = "Notification Template";
        public IEnumerable<string> Claims = new List<string>();
        public IBrowserFile? UploadImageFile { get; set; }

        public string? Base64EncodedImageData { set; get; }

        public List<EnumBaseDto> NotificationTypes { set; get; } = new List<EnumBaseDto>();

        public Radzen.Blazor.RadzenTextArea NotificationTemplateDescription { get; set; }

        public bool HidePost { set; get; }
        public bool HideService { set; get; }
        public bool HideUrlTextBox { set; get; }

        public NotificationTemplate()
        {
        }

        [Parameter]
        public string? Id { get; set; }
        protected async override Task OnInitializedAsync()
        {
            if (!Guid.TryParse(Id, out Guid notificationTemplateId))
                notificationTemplateId = Guid.Empty;

            EditNotificationTemplateId = notificationTemplateId;

            var authstate = await _authenticationStateAsync.GetAuthenticationStateAsync();
            var user = authstate.User;

            CurrentUserId = Guid.TryParse(user.Claims.FirstOrDefault(x => x.Type.EndsWith("primarysid"))?.Value ?? string.Empty, out Guid loginUser) ? loginUser : null;

            NotificationTypes = Enum.GetValues(typeof(Core.Enum.MarketingNotificationType)).Cast<Core.Enum.MarketingNotificationType>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = s.GetDescriptionOrName() }).ToList();
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["NotificationTemplates"];
                    await GetNotificationTemplates();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetNotificationTemplates()
        {
            var result = await _notificationTemplateService.GetListAsync();

            if (result.IsSuccess == true)
                NotificationTemplates = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }
        
        public async Task GetPosts()
        {
            var result = await _postService.GetListAsync();

            if (result.IsSuccess == true)
                Posts = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }
        
        public async Task GetServices()
        {
            var result = await _serviceService.GetListAsync();

            if (result.IsSuccess == true)
                Services = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task CreateNotificationTemplate()
        {
            await InvokeAsync(async () =>
            {
                if (UploadImageFile is null)
                {
                    if (
                        EditNotificationTemplateId == Guid.Empty
                        || EditNotificationTemplateId != Guid.Empty
                        && (
                            CreateUpdateNotificationTemplate.ImageId == null
                            || CreateUpdateNotificationTemplate.ImageId.Value == Guid.Empty
                        )
                    )
                        throw new FailedOperation(L["AppConfig.ImportLogoAndIcon"]);
                }

                if (UploadImageFile is not null)
                {
                    var fileId = await _uploadService.UploadImage1(UploadImageFile);
                    CreateUpdateNotificationTemplate.ImageId = fileId;
                }

                if (CreateUpdateNotificationTemplate.NotificationType != (int)MarketingNotificationType.News && CreateUpdateNotificationTemplate.NotificationType != (int)MarketingNotificationType.Service)
                    CreateUpdateNotificationTemplate.PostId = Guid.Empty;

                if (CreateUpdateNotificationTemplate.NotificationType != (int)MarketingNotificationType.URL)
                    CreateUpdateNotificationTemplate.UrlRef = string.Empty;

                if (EditNotificationTemplateId == Guid.Empty)
                {
                    CreateUpdateNotificationTemplate.CreatedBy = CurrentUserId;
                    CreateUpdateNotificationTemplate.ModifiedBy = CurrentUserId;

                    var result = await _notificationTemplateService.CreateAsync(CreateUpdateNotificationTemplate);
                    if (result.IsSuccess == false)
                    {
                        NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
                    }
                    else
                    {
                        HideNewModal();
                    }
                }
                else
                {
                    CreateUpdateNotificationTemplate.ModifiedBy = CurrentUserId;

                    var result = await _notificationTemplateService.UpdateAsync(CreateUpdateNotificationTemplate, EditNotificationTemplateId);
                    if (result.IsSuccess == false)
                    {
                        NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
                    }
                    else
                    {
                        HideNewModal();
                    }
                }
                
                await GetNotificationTemplates();
            }, EditNotificationTemplateId == Guid.Empty ? ActionType.Create : ActionType.Update, true);
        }

        public async Task DeleteNotificationTemplate(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _notificationTemplateService.DeleteAsync(id);
                await GetNotificationTemplates();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteNotificationTemplate(id);
            }
        }

        public async Task ShowCreateUpdateModal(NotificationTemplateDto? notificationTemplate = null)
        {
            await OnChangeSelectWebBanner((int?)notificationTemplate?.NotificationType ?? 0);

            CreateUpdateNotificationTemplate = new CreateUpdateNotificationTemplateDto();
            EditNotificationTemplateId = Guid.Empty;
            UploadImageFile = null;
            Base64EncodedImageData = null;

            if (notificationTemplate != null)
            {
                CreateUpdateNotificationTemplate = ObjectMapper.Map<NotificationTemplateDto, CreateUpdateNotificationTemplateDto>(notificationTemplate);
                EditNotificationTemplateId = notificationTemplate.Id;

                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        using (var response = await client.GetAsync(notificationTemplate.ImageUrl))
                        {
                            byte[] imageBytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                            Base64EncodedImageData = Convert.ToBase64String(imageBytes);
                        }
                    }
                }
                catch
                {
                    Base64EncodedImageData = null;
                }
            }

            CreateUpdateModal.Show();
        }

        public void HideNewModal()
        {
            CreateUpdateModal.Hide();
        }

        async Task OnChangeImageFile(InputFileChangeEventArgs e)
        {
            await InvokeAsync(async () =>
            {
                UploadImageFile = null;
                UploadImageFile = e.File;

                using (var ms = new MemoryStream())
                {
                    await e.File.OpenReadStream(25214400).CopyToAsync(ms);
                    ms.Seek(0, SeekOrigin.Begin);

                    var bytes = ms.ToArray();
                    Base64EncodedImageData = Convert.ToBase64String(bytes);
                }

                if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                    throw new FailedOperation(@L["FileSoBig"]);
            }, ActionType.UploadFile, false);
        }

        void OnMessgeContentChange(string messageContent)
        {
            if (CreateUpdateNotificationTemplate == null)
                CreateUpdateNotificationTemplate = new CreateUpdateNotificationTemplateDto();

            if (!string.IsNullOrEmpty(CreateUpdateNotificationTemplate.Description) && CreateUpdateNotificationTemplate.Description.LastOrDefault() != ' ')
                CreateUpdateNotificationTemplate.Description += " ";

            CreateUpdateNotificationTemplate.Description += messageContent;

            NotificationTemplateDescription.Element.FocusAsync();
        }

        async Task OnChangeSelectWebBanner(object value)
        {
            switch ((int)value)
            {
                case (int)MarketingNotificationType.Service:
                    await GetServices();
                    HideUrlTextBox = true;
                    HidePost = true;
                    HideService = false;
                    break;

                case (int)MarketingNotificationType.News:
                    await GetPosts();
                    HideUrlTextBox = true;
                    HidePost = false;
                    HideService = true;
                    break;

                case (int)MarketingNotificationType.URL:
                    HideUrlTextBox = false;
                    HideService = true;
                    HidePost = true;
                    break;

                default:
                    HideUrlTextBox = true;
                    HideService = true;
                    HidePost = true;
                    break;
            }
        }
    }
}