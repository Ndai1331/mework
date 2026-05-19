using Blazorise;
using Contract;
using Contract.BloodTypes;
using Contract.Countrys;
using Contract.Districts;
using Contract.Identity.UserManager;
using Contract.MedicalHistories;
using Contract.Patients.PatientBloodPressures;
using Contract.Patients.PatientBMIs;
using Contract.Patients.PatientGlycemicIndexs;
using Contract.Provinces;
using Contract.Wards;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin.Companies.User
{
    public partial class CompanyUserDetailView
    {
        public List<BloodTypeDto> BloodTypes { get; set; } = new List<BloodTypeDto>();

        public List<CountryDto> Countries { get; set; } = new List<CountryDto>();
        public List<ProvinceDto> Provinces { get; set; } = new List<ProvinceDto>();
        public List<DistrictDto> Districts { get; set; } = new List<DistrictDto>();
        public List<WardDto> Wards { get; set; } = new List<WardDto>();

        public List<UserDto> Patients = new List<UserDto>();

        List<EnumBaseDto> Relationships { get; set; } = new List<EnumBaseDto>();

    
        public Guid EditPatientId { get; set; } = Guid.Empty;

        public UpdateUserDto AddUpdatePatientInfo = new UpdateUserDto();

        List<string>? RoleNames { get; set; }

        [Inject] IMessageService _messageService { get; set; }

        public string HeaderTitle = "";

        public bool IsLoading { get; set; } = true;
        public bool IsShowTab => EditPatientId != Guid.Empty;

        Guid? CurrentUserId { set; get; }

        public IBrowserFile? UploadImageFile { get; set; }
        public string Base64EncodedImageData { set; get; }

        public CompanyUserDetailView()
        {
        }

        [Parameter]
        public string? Id { get; set; }

        protected async override Task OnInitializedAsync()
        {
            IsLoading = true;

            if (!Guid.TryParse(Id, out Guid patientId))
                patientId = Guid.Empty;

            EditPatientId = patientId;

            var authstate = await GetAuthenticationStateAsync.GetAuthenticationStateAsync();
            var user = authstate.User;

            CurrentUserId = Guid.TryParse(user.Claims.FirstOrDefault(x => x.Type.EndsWith("primarysid"))?.Value ?? string.Empty, out Guid loginUser) ? loginUser : null;

            Relationships = Enum.GetValues(typeof(Core.Enum.RelationshipEnum)).Cast<Core.Enum.RelationshipEnum>().ToArray().Select(s => new EnumBaseDto { Value = (int)s, Text = L[$"Enum:RelationshipEnum:{(int)s}"] }).ToList();

            IsLoading = false;
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    IsLoading = true;

                    HeaderTitle = L["PatientInfo"];
                    await GetPatient();

                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);

                await InvokeAsync(async () =>
                {
              

                    await GetCountries();


                    if (AddUpdatePatientInfo != null && AddUpdatePatientInfo.ProvinceId != null)
                    {
                        await GetProvinceById(AddUpdatePatientInfo.ProvinceId.Value);
                    }
                    if (AddUpdatePatientInfo != null && AddUpdatePatientInfo.DistrictId != null)
                    {
                        await GetDistrictById(AddUpdatePatientInfo.DistrictId.Value);
                    }

                    if (AddUpdatePatientInfo != null && AddUpdatePatientInfo.WardId != null)
                    {
                        await GetWardById(AddUpdatePatientInfo.WardId.Value);
                    }


                    await GetBloodTypes();

                    await GetPatients();
                    StateHasChanged();
                }, ActionType.LoadData, false).ConfigureAwait(false);
            }
        }

        public async Task GetWardById(Guid id)
        {
            var data = await _wardService.GetByIdAsync(id);
            Wards.Add(data);
        }

        public async Task GetProvinceById(Guid id)
        {
            var data = await _provinceService.GetByIdAsync(id);
            Provinces.Add(data);
        }
        public async Task GetDistrictById(Guid id)
        {
            var data = await _districtService.GetByIdAsync(id);
            Districts.Add(data);
        }


        public async Task GetPatient()
        {
            var result = await _patientService.GetWithNavigationProperties(EditPatientId);

            AddUpdatePatientInfo = new UpdateUserDto();
            AddUpdatePatientInfo.IsActive = true;

            if (result.IsSuccess == true)
            {
                var userWithNavigation = result.Data;

                if (userWithNavigation != null && userWithNavigation.User != null)
                {
                    AddUpdatePatientInfo = ObjectMapper.Map<UpdateUserDto>(userWithNavigation.User);
                    AddUpdatePatientInfo.PositionId = userWithNavigation.Position?.Id != Guid.Empty ? userWithNavigation.Position?.Id : null;

                    RoleNames = userWithNavigation.RoleNames.Any() ? userWithNavigation.RoleNames : null;

                    
                }
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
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

        public async Task GetBloodTypes()
        {
            BloodTypes = await _bloodTypeService.GetListAsync();
        }

        public async Task GetCountries(string? search = null)
        {
            CountryFilterPagingDto filter = new CountryFilterPagingDto()
            {
                FilterText = search ?? string.Empty,
                Take = 0
            };

            Countries = await _countryService.GetListAsync(filter);
        }

        public async Task GetProvinces(string? search = null, string? countryCode = null)
        {
            ProvinceFilterPagingDto filter = new ProvinceFilterPagingDto()
            {
                FilterText = search ?? string.Empty,
                CountryCode = countryCode,
                Take = 0
            };

            Provinces = await _provinceService.GetListAsync(filter);
        }

        public async Task GetDistricts(string? search = null, Guid? provinceId = null, string? countryCode = null)
        {
            DistrictFilterPagingDto filter = new DistrictFilterPagingDto()
            {
                FilterText = search ?? string.Empty,
                CountryCode = countryCode,
                ProvinceId = provinceId,
                Take = 0
            };

            Districts = await _districtService.GetListAsync(filter);
        }

        public async Task GetWards(string? search = null, Guid? districtId = null, Guid? provinceId = null, string? countryCode = null)
        {
            WardFilterPagingDto filter = new WardFilterPagingDto()
            {
                FilterText = search ?? string.Empty,
                CountryCode = countryCode,
                ProvinceId = provinceId,
                DistrictId = districtId,
                Take = 0
            };

            Wards = await _wardService.GetListAsync(filter);
        }

        #region Patient
        public async Task CreateUpdatePatientInfo()
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                if (UploadImageFile is null && string.IsNullOrEmpty(AddUpdatePatientInfo.AvatarURL))
                {
                    throw new FailedOperation(L["AppConfig.ImportLogoAndIcon"]);
                }

                if (UploadImageFile is not null)
                {
                    var fileUpload = await _uploadService.UploadImage(UploadImageFile);

                    AddUpdatePatientInfo.AvatarURL = fileUpload.Url;
                }

                AddUpdatePatientInfo.UserName = AddUpdatePatientInfo.PhoneNumber;
                AddUpdatePatientInfo.Roles = RoleNames ?? new List<string>();
                AddUpdatePatientInfo.ModifiedBy = CurrentUserId;

                if (EditPatientId == Guid.Empty)
                {
                    AddUpdatePatientInfo.CreatedBy = CurrentUserId;

                    CreateUserDto NewPatient = ObjectMapper.Map<CreateUserDto>(AddUpdatePatientInfo);

                    var result = await _patientService.CreateUserWithNavigationPropertiesAsync(NewPatient);

                    if (result.IsSuccess == true)
                    {
                        EditPatientId = result.Data.Id;

                        _navigationManager.NavigateTo($"/patients/{EditPatientId}");
                    }
                    else
                        NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
                }
                else
                {
                    await _patientService.UpdateAsync(AddUpdatePatientInfo, EditPatientId);
                }

                await GetPatient();
            }, EditPatientId == Guid.Empty ? ActionType.Create : ActionType.Update, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task DeletePatient(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                await _patientService.DeleteAsync(id);

                _navigationManager.NavigateTo("/patients");
            }, ActionType.Delete, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeletePatient(id);
            }
        }

        async Task OnChangeImageFile(InputFileChangeEventArgs e)
        {
            IsLoading = true;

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

            await Task.Yield();
            IsLoading = false;
        }
        #endregion

        public void GoToBack()
        {
            _navigationManager.NavigateTo("/company-users");
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }

        async Task OnChangeCountry(object value)
        {
            var countryId = (Guid)value;

            var countryData = Countries.FirstOrDefault(x => x.Id == countryId);

            await GetProvinces(null, countryData?.Code);
            //await GetDistricts(null, null, countryData?.Code);
            //await GetWards(null, null, null, countryData?.Code);

            AddUpdatePatientInfo.ProvinceId = null;
            AddUpdatePatientInfo.DistrictId = null;
            AddUpdatePatientInfo.WardId = null;
        }

        async Task OnCountryFilter(object value)
        {
            await GetCountries((string)value);
        }

        async Task OnChangeProvince(object value)
        {
            var provinceId = (Guid?)value;
            var countryData = Countries.FirstOrDefault(x => x.Id == AddUpdatePatientInfo.CountryId);

            await GetDistricts(null, provinceId, countryData?.Code);
            //await GetWards(null, null, provinceId, countryData?.Code);
            AddUpdatePatientInfo.DistrictId = null;
            AddUpdatePatientInfo.WardId = null;
        }

        async Task OnProvinceFilter(object value)
        {
            var countryData = Countries.FirstOrDefault(x => x.Id == AddUpdatePatientInfo.CountryId);
            await GetProvinces((string)value, countryData?.Code);
        }

        async Task OnChangeDistrict(object value)
        {
            var districtId = (Guid?)value;
            var countryData = Countries.FirstOrDefault(x => x.Id == AddUpdatePatientInfo.CountryId);

            await GetWards(null, districtId, AddUpdatePatientInfo.ProvinceId, countryData?.Code);

            AddUpdatePatientInfo.WardId = null;
        }

        async Task OnDistrictFilter(object value)
        {
            var countryData = Countries.FirstOrDefault(x => x.Id == AddUpdatePatientInfo.CountryId);
            await GetDistricts((string)value, AddUpdatePatientInfo.ProvinceId, countryData?.Code);
        }

        async Task OnWardFilter(object value)
        {
            var countryData = Countries.FirstOrDefault(x => x.Id == AddUpdatePatientInfo.CountryId);
            await GetWards((string)value, AddUpdatePatientInfo.DistrictId, AddUpdatePatientInfo.ProvinceId, countryData?.Code);
        }
    }
}