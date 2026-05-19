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
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.Wards;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin.PatientInfos
{
    public partial class CreateEditPatientInfo
    {
        public List<PatientBMIDto> BMIs { get; set; } = new List<PatientBMIDto>();
        public List<PatientGlycemicIndexDto> GlycemicIndexs { get; set; } = new List<PatientGlycemicIndexDto>();
        public List<PatientBloodPressureDto> BloodPressures { get; set; } = new List<PatientBloodPressureDto>();
        public List<MedicalHistoryDto> MedicalHistories { get; set; } = new List<MedicalHistoryDto>();
        public List<BloodTypeDto> BloodTypes { get; set; } = new List<BloodTypeDto>();

        public List<CountryDto> Countries { get; set; } = new List<CountryDto>();
        public List<ProvinceDto> Provinces { get; set; } = new List<ProvinceDto>();
        public List<DistrictDto> Districts { get; set; } = new List<DistrictDto>();
        public List<WardDto> Wards { get; set; } = new List<WardDto>();

        public List<UserDto> Patients = new List<UserDto>();

        List<EnumBaseDto> Relationships { get; set; } = new List<EnumBaseDto>();

        public Guid EditBMIId { get; set; } = Guid.Empty;
        public Guid EditGlycemicIndexId { get; set; } = Guid.Empty;
        public Guid EditBloodPressureId { get; set; } = Guid.Empty;
        public Guid EditMedicalHistoryId { get; set; } = Guid.Empty;
        public Guid EditPatientId { get; set; } = Guid.Empty;
        public XMLFilterPagingDto FilterHistory = new XMLFilterPagingDto();

        public List<XML_CHECKINDto> Checkins = new List<XML_CHECKINDto>();
        public string? ContentMessage { get; set; }

        public UpdateUserDto AddUpdatePatientInfo = new UpdateUserDto();
        public CreateUpdatePatientBMIDto AddUpdateBMI = new CreateUpdatePatientBMIDto();
        public CreateUpdatePatientGlycemicIndexDto AddUpdateGlycemicIndex = new CreateUpdatePatientGlycemicIndexDto();
        public CreateUpdatePatientBloodPressureDto AddUpdateBloodPressure = new CreateUpdatePatientBloodPressureDto();
        public CreateUpdateMedicalHistoryDto AddUpdateMedicalHistory = new CreateUpdateMedicalHistoryDto();

        List<string>? RoleNames { get; set; }

        [Inject] IMessageService _messageService { get; set; }

        public string HeaderTitle = "Patient Info";
        public string CreateUpdateName = "Create new patient";

        public bool IsLoading { get; set; } = true;
        public bool IsShowTab => EditPatientId != Guid.Empty;

        Guid? CurrentUserId { set; get; }

        public IBrowserFile? UploadImageFile { get; set; }
        public string Base64EncodedImageData { set; get; }

        public CreateEditPatientInfo()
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
                    if (EditPatientId != Guid.Empty)
                    {
                        await GetCheckIns();
                    }
                    CreateUpdateName = EditPatientId != Guid.Empty ? $"Update patient info: {AddUpdatePatientInfo.FirstName + " " + AddUpdatePatientInfo.LastName}" : "Create new patient";
                    await GetBMIs();
                    await GetGlycemicIndexs();
                    await GetBloodPressures();
                    await GetMedicalHistories();

                    await GetCountries();
                    await GetProvinces();
                    await GetBloodTypes();
                    // await GetPatients();
                    StateHasChanged();
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }
        public async Task GetCheckIns()
        {
            FilterHistory.MA_BN = AddUpdatePatientInfo.UserCode;
            var result = await _checkinService.GetListAsync(FilterHistory);
            if (result.IsSuccess)
            {
                Checkins = result.Data;
            }
            else
            {
                NotifyMessage(NotificationSeverity.Error, $"Checkin: {result.Message}", 4000);
            }

            if (Checkins == null || Checkins.Count == 0)
            {
                ContentMessage = "Không tìm thấy thông tin";
            }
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

                    if(AddUpdatePatientInfo.ProvinceId.HasValue && AddUpdatePatientInfo.ProvinceId != Guid.Empty)
                    {
                        await GetDistricts(string.Empty, AddUpdatePatientInfo.ProvinceId.Value);
                    }
                    if(AddUpdatePatientInfo.DistrictId.HasValue && AddUpdatePatientInfo.DistrictId != Guid.Empty)
                    {
                        await GetWards(string.Empty, AddUpdatePatientInfo.DistrictId.Value);
                    }
                    RoleNames = userWithNavigation.RoleNames.Any() ? userWithNavigation.RoleNames : null;
                }
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        // public async Task GetPatients()
        // {
        //     UserFilterPagingModel model = new UserFilterPagingModel()
        //     {
        //         Take = 0,
        //         CreatedBy = CurrentUserId,
        //         RoleName = RoleClaimEnum.PATIENT.ToString()
        //     };

        //     var result = await _patientService.GetListByRoles(model);

        //     if (result.IsSuccess == true)
        //         Patients = result.Data;
        //     else
        //         NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        // }

        public async Task GetBMIs()
        {
            BMIs = new List<PatientBMIDto>();

            var result = await _bMIService.GetListAsync(EditPatientId);
            if (result.IsSuccess == true)
                BMIs = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task GetGlycemicIndexs()
        {
            GlycemicIndexs = new List<PatientGlycemicIndexDto>();

            var result = await _glycemicIndexService.GetListAsync(EditPatientId);
            if (result.IsSuccess == true)
                GlycemicIndexs = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task GetBloodPressures()
        {
            BloodPressures = new List<PatientBloodPressureDto>();

            var result = await _bloodPressureService.GetListAsync(EditPatientId);
            if (result.IsSuccess == true)
                BloodPressures = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task GetMedicalHistories()
        {
            MedicalHistories = await _medicalHistoryService.GetListByPatientIdAsync(EditPatientId.ToString());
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
            if(provinceId == null || provinceId == Guid.Empty)
            {
                return;
            }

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
            if(districtId == null && districtId == Guid.Empty)
            {
                return;
            }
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

        #region BMI
        public async Task CreateUpdateBMI()
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                AddUpdateBMI.PatientId = EditPatientId;

                if (EditBMIId == Guid.Empty)
                {
                    var bmi = await _bMIService.CreateAsync(AddUpdateBMI);

                    if (bmi.IsSuccess == true)
                        EditBMIId = bmi.Data.Id;
                }
                else
                {
                    await _bMIService.UpdateAsync(AddUpdateBMI, EditBMIId);
                }

                await GetBMIs();
                ResetCreateUpdateBMIPanel();
            }, EditBMIId == Guid.Empty ? ActionType.Create : ActionType.Update, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task DeleteBMI(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                await _bMIService.DeleteAsync(id);
                await GetBMIs();
                ResetCreateUpdateBMIPanel();
            }, ActionType.Delete, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task ShowConfirmDeleteBMIMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteBMI(id);
            }
        }

        public void ResetCreateUpdateBMIPanel(PatientBMIDto? bmi = null)
        {
            AddUpdateBMI = new CreateUpdatePatientBMIDto();
            EditBMIId = Guid.Empty;

            if (bmi != null)
            {
                AddUpdateBMI = ObjectMapper.Map<PatientBMIDto, CreateUpdatePatientBMIDto>(bmi);
                EditBMIId = bmi.Id;
            }
        }
        #endregion

        #region Glycemic Index
        public async Task CreateUpdateGlycemicIndex()
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                AddUpdateGlycemicIndex.PatientId = EditPatientId;

                if (EditGlycemicIndexId == Guid.Empty)
                {
                    var glycemicIndex = await _glycemicIndexService.CreateAsync(AddUpdateGlycemicIndex);

                    if (glycemicIndex.IsSuccess == true)
                        EditGlycemicIndexId = glycemicIndex.Data.Id;
                }
                else
                {
                    await _glycemicIndexService.UpdateAsync(AddUpdateGlycemicIndex, EditGlycemicIndexId);
                }

                await GetGlycemicIndexs();
                ShowCreateUpdateGlycemicIndexPanel();
            }, EditGlycemicIndexId == Guid.Empty ? ActionType.Create : ActionType.Update, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task DeleteGlycemicIndex(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                await _glycemicIndexService.DeleteAsync(id);
                await GetGlycemicIndexs();
                ShowCreateUpdateGlycemicIndexPanel();
            }, ActionType.Delete, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task ShowConfirmDeleteGlycemicIndexMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteGlycemicIndex(id);
            }
        }

        public void ShowCreateUpdateGlycemicIndexPanel(PatientGlycemicIndexDto? glycemicIndex = null)
        {
            AddUpdateGlycemicIndex = new CreateUpdatePatientGlycemicIndexDto();
            EditGlycemicIndexId = Guid.Empty;

            if (glycemicIndex != null)
            {
                AddUpdateGlycemicIndex = ObjectMapper.Map<PatientGlycemicIndexDto, CreateUpdatePatientGlycemicIndexDto>(glycemicIndex);
                EditGlycemicIndexId = glycemicIndex.Id;
            }
        }
        #endregion

        #region Blood Pressures
        public async Task CreateUpdateBloodPressure()
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                AddUpdateBloodPressure.PatientId = EditPatientId;

                if (EditBloodPressureId == Guid.Empty)
                {
                    var bloodPressure = await _bloodPressureService.CreateAsync(AddUpdateBloodPressure);

                    if (bloodPressure.IsSuccess == true)
                        EditBloodPressureId = bloodPressure.Data.Id;
                }
                else
                {
                    await _bloodPressureService.UpdateAsync(AddUpdateBloodPressure, EditBloodPressureId);
                }

                await GetBloodPressures();
                ResetCreateUpdateBloodPressurePanel();
            }, EditBloodPressureId == Guid.Empty ? ActionType.Create : ActionType.Update, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task DeleteBloodPressure(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                await _bloodPressureService.DeleteAsync(id);
                await GetBloodPressures();
                ResetCreateUpdateBloodPressurePanel();
            }, ActionType.Delete, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task ShowConfirmDeleteBloodPressureMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteBloodPressure(id);
            }
        }

        public void ResetCreateUpdateBloodPressurePanel(PatientBloodPressureDto? bloodPressure = null)
        {
            AddUpdateBloodPressure = new CreateUpdatePatientBloodPressureDto();
            EditBloodPressureId = Guid.Empty;

            if (bloodPressure != null)
            {
                AddUpdateBloodPressure = ObjectMapper.Map<PatientBloodPressureDto, CreateUpdatePatientBloodPressureDto>(bloodPressure);
                EditBloodPressureId = bloodPressure.Id;
            }
        }
        #endregion

        #region Medical History
        public async Task CreateUpdateMedicalHistory()
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                AddUpdateMedicalHistory.PatientId = EditPatientId;

                if (EditMedicalHistoryId == Guid.Empty)
                {
                    var medicalHistory = await _medicalHistoryService.CreateAsync(AddUpdateMedicalHistory);

                    EditMedicalHistoryId = medicalHistory.Id;
                }
                else
                {
                    await _medicalHistoryService.UpdateAsync(AddUpdateMedicalHistory, EditMedicalHistoryId);
                }

                await GetMedicalHistories();
                ResetCreateUpdateMedicalHistoryPanel();
            }, EditMedicalHistoryId == Guid.Empty ? ActionType.Create : ActionType.Update, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task DeleteMedicalHistory(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                await _medicalHistoryService.DeleteAsync(id);
                await GetMedicalHistories();
                ResetCreateUpdateMedicalHistoryPanel();
            }, ActionType.Delete, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task ShowConfirmDeleteMedicalHistoryMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteMedicalHistory(id);
            }
        }

        public void ResetCreateUpdateMedicalHistoryPanel(MedicalHistoryDto? medicalHistory = null)
        {
            AddUpdateMedicalHistory = new CreateUpdateMedicalHistoryDto();
            EditMedicalHistoryId = Guid.Empty;

            if (medicalHistory != null)
            {
                AddUpdateMedicalHistory = ObjectMapper.Map<MedicalHistoryDto, CreateUpdateMedicalHistoryDto>(medicalHistory);
                EditMedicalHistoryId = medicalHistory.Id;
            }
        }
        #endregion

        public void GoToBack()
        {
            _navigationManager.NavigateTo("/patients");
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }

        async Task OnChangeCountry(object value)
        {
            Guid countryId = Guid.Empty;
            try
            {
                Guid.TryParse(value.ToString(), out countryId);
            }catch (Exception)
            {
                countryId = Guid.Empty;
            }

            if(countryId == Guid.Empty)
            {
                Provinces = new List<ProvinceDto>();    
                Districts = new List<DistrictDto>();
                Wards = new List<WardDto>();
                AddUpdatePatientInfo.CountryId = null;
                AddUpdatePatientInfo.ProvinceId = null;
                AddUpdatePatientInfo.DistrictId = null;
                AddUpdatePatientInfo.WardId = null;
                return;
            }


            var countryData = Countries.FirstOrDefault(x => x.Id == countryId);
            await GetProvinces(null, countryData?.Code);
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

            Guid provinceId = Guid.Empty;
            try
            {
                Guid.TryParse(value.ToString(), out provinceId);
            }catch (Exception)
            {
                provinceId = Guid.Empty;
            }

            if(provinceId == Guid.Empty)
            {
                Districts = new List<DistrictDto>();
                Wards = new List<WardDto>();
                AddUpdatePatientInfo.ProvinceId = null;
                AddUpdatePatientInfo.DistrictId = null;
                AddUpdatePatientInfo.WardId = null;
                return;
            }

            var countryData = Countries.FirstOrDefault(x => x.Id == AddUpdatePatientInfo.CountryId);
            await GetDistricts(null, provinceId, countryData?.Code);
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

            Guid districtId = Guid.Empty;
            try
            {
                Guid.TryParse(value.ToString(), out districtId);
            }catch (Exception)
            {
                districtId = Guid.Empty;
            }

            if(districtId == Guid.Empty)
            {
                Wards = new List<WardDto>();
                AddUpdatePatientInfo.DistrictId = null;
                AddUpdatePatientInfo.WardId = null;
                return;
            }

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

        async Task GotoDetail_KSKBNN(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/KSKBNN/{MaLK}");
        }
        async Task GotoDetail_TH(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/TH/{MaLK}");
        }
        async Task GotoDetail_DT(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/THUOC/{MaLK}");
        }
        async Task GotoDetail_CLS(string MaLK)
        {
            _navigationManager.NavigateTo($"/company-result-examinations/DVCLS/{MaLK}");
        }
    }
}