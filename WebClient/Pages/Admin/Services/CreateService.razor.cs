using Blazorise;
using Contract;
using Contract.Genders;
using Contract.ICD10s;
using Contract.Services;
using Contract.ServiceTypes;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin.Services
{
    public partial class CreateService
    {
        public ServiceDto Service = new ServiceDto();
        public CreateUpdateServiceDto NewService = new CreateUpdateServiceDto();
        public CreateUpdateServiceDto CreatingService = new CreateUpdateServiceDto();
        public Guid? CreateServiceId { get; set; }
        [Inject] IMessageService _messageService { get; set; }

        public List<ServiceTypeDto> ServiceTypes { get; set; } = new List<ServiceTypeDto>();
        public List<ICD10Dto> ICD10List { get; set; } = new List<ICD10Dto>();
        public List<GenderDto> Genders { get; set; } = new List<GenderDto>();
        public Guid? SelectedServiceTypeId;
        public int? SelectedGender;
        public Guid? ImageEditId;

        public Modal CreateModal;
        public Modal CreatingModal;
        public string HeaderTitle = "Create Service";
        public IEnumerable<string> Claims = new List<string>();
        public List<string> Tags = new List<string>();
        public List<Guid> ICD10s = new List<Guid>();
        public IBrowserFile? ImageFile { get; set; }
        public string Base64EncodedImageData { set; get; }

        private BaseFilterPagingDto FilterICD10 = new BaseFilterPagingDto();
        public int DefaultPageSize { set; get; } = 20;
        public bool IsLoading { get; set; } = true;
        [Parameter]
        public string Id { get; set; }
        public CreateService()
        {
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    IsLoading = false;
                    HeaderTitle = L["CreateService"];
                    CreatingService = new CreateUpdateServiceDto();
                    await GetServiceType();
                    await GetGender();
                    await GetICD10();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }
        public async Task GetServiceType()
        {
            ServiceTypes = await _serviceTypeService.GetListAsync();
        }
        public async Task GetICD10()
        {
            var result = await _icd10Service.GetListAsync(FilterICD10);
            await Task.Yield();

            if (result.IsSuccess == true)
            {
                ICD10List = result.Data.Result;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

        }

        public async Task GetGender()
        {
            Genders = ((Gender[])Enum.GetValues(typeof(Gender))).Select(c => new GenderDto() { Value = (int)c, Text = c.ToString() }).ToList();

            SelectedGender = Genders.FirstOrDefault().Value;

        }

        public async Task OnCreateService()
        {
            try
            {
                CreatingService.Tags = string.Join(",", Tags);
                CreatingService.Icd10 = string.Join(",", ICD10s.Select(x => x.ToString()));
                CreatingService.ServiceTypeId = SelectedServiceTypeId;
                CreatingService.Gender = SelectedGender.Value;

                var result = await _serviceService.CreateAsync(input: CreatingService);
                if (result.IsSuccess)
                {
                    NotifyMessage(NotificationSeverity.Success, "Create Success", 4000);
                    BackToList();
                }
                else
                {
                    NotifyMessage(NotificationSeverity.Error, result.Message, 4000);
                }
            }
            catch (Exception ex)
            {
                NotifyMessage(NotificationSeverity.Error, ex.Message, 4000);
            }

        }

        async Task OnChangeImageFile(InputFileChangeEventArgs e)
        {
            await InvokeAsync(async () =>
            {
                ImageFile = null;
                ImageFile = e.File;
                var fileId = await _uploadService.UploadImage1(ImageFile);
                CreatingService.ImageId = fileId;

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

        public async Task TagOnChange(string value)
        {
            if (!Tags.Any(x => x.Trim().ToLower().Equals(value.Trim().ToLower())))
                Tags.Add(value);
            CreatingService.Tags = "";
            await JSRuntime.InvokeVoidAsync("eval", $@"document.getElementsByName(""txtarea_tag"")[0].focus()");
        }

        public void RemoveTag(string value)
        {
            Tags.Remove(value);
        }


        async Task BackToList()
        {
            _navigationManager.NavigateTo($"services");
        }

        void SetValueServiceType()
        {
            CreatingService.ServiceTypeId = SelectedServiceTypeId;
        }

        async Task OnTextChangeICD(string value)
        {

            FilterICD10.Skip = 0;
            FilterICD10.Take = DefaultPageSize;
            FilterICD10.Name = (string)value;

            await GetICD10();

        }
        
    }
}