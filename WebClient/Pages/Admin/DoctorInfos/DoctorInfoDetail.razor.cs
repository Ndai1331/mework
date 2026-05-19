using Blazorise;
using Contract.DoctorInfos;
using Contract.DoctorWorkHours;
using Contract.Identity.UserManager;
using Contract.Positions;
using Contract.Services;
using Contract.Specialties;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Radzen;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin.DoctorInfos
{
    public partial class DoctorInfoDetail
    {
        public DoctorInfoWithNavigationDto? DoctorInfo = new DoctorInfoWithNavigationDto();
        public List<SpecialtyDto> Specialties { get; set; } = new List<SpecialtyDto>();
        public List<ServiceDto> Services { get; set; } = new List<ServiceDto>();
        public List<DoctorWorkHourDto> EditDoctorWorkHours = new List<DoctorWorkHourDto>();
        public List<PositionDto> Positions { get; set; } = new List<PositionDto>();
        List<DoctorWorkHourDto> LoadEditDoctorWorkHours = new List<DoctorWorkHourDto>();

        public CreateUpdateDoctorInfoWithNavigationDto CreateUpdateDoctorInfo = new CreateUpdateDoctorInfoWithNavigationDto();
        public CreateUserDto CreateUser { get; set; } = new CreateUserDto();
        public UpdateUserDto UpdateUser { get; set; } = new UpdateUserDto();

        public Guid EditUserId { get; set; } = Guid.Empty;
        public Guid EditDoctorInfoId { get; set; } = Guid.Empty;

        public string HeaderTitle = "Doctor Info";
        public string CreateUpdateName = "Create new doctor";

        public IBrowserFile? UploadImageFile { get; set; }
        public string Base64EncodedImageData { set; get; }

        public bool IsLoading { get; set; } = true;

        private UserWithNavigationPropertiesDto UserInfo = new UserWithNavigationPropertiesDto();


        [Inject] IMessageService _messageService { get; set; }

        public DoctorInfoDetail()
        {
            UpdateUser.IsActive = true;
            CreateUser.IsActive = true;
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    IsLoading = true;

                    CreateUser.IsActive = true;

                    HeaderTitle = L["DoctorInfo"];
                    await GetDoctorDetailAsync();
                    await GetPositionsAsync();
                    await GetSpecialtiesAsync();
                    await GetServicesAsync();

                    CreateUpdateName = DoctorInfo != null ? $"Update doctor info: {DoctorInfo.DoctorInfo.DoctorName?.Trim() ?? string.Empty}" : "Create new doctor";

                    CreateUpdateDoctorInfo = new CreateUpdateDoctorInfoWithNavigationDto();
                    if (DoctorInfo != null)
                    {
                        EditUserId = DoctorInfo.User.Id;

                        CreateUpdateDoctorInfo.DoctorInfo = ObjectMapper.Map<DoctorInfoDto, CreateUpdateDoctorInfoDto>(DoctorInfo.DoctorInfo);
                        CreateUpdateDoctorInfo.SpecialtyIds = DoctorInfo.SpecialtyIds;
                        CreateUpdateDoctorInfo.ServiceIds = DoctorInfo.ServiceIds;

                        UpdateUser = ObjectMapper.Map<UpdateUserDto>(DoctorInfo.User);
                        UpdateUser.PositionId = DoctorInfo.Position?.Id;
                    }

                    await GetDoctorWorkHours();
                    await GetUserInfoAsync();

                    InitDoctorWorkHour();

                    IsLoading = false;

                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetPositionsAsync()
        {
            Positions = await _positionService.GetListAsync();
        }

        public async Task GetDoctorDetailAsync()
        {
            DoctorInfo = null;
            Base64EncodedImageData = string.Empty;

            if (EditDoctorInfoId != Guid.Empty)
                DoctorInfo = await _doctorInfoService.GetWithNavigationPropertiesByUserId(EditDoctorInfoId);

            EditUserId = EditDoctorInfoId;




            //else if (EditDoctorInfoId == Guid.Empty && EditUserId != Guid.Empty)
            //{
            //    DoctorInfo = await _doctorInfoService.GetWithNavigationPropertiesByUserId(EditUserId);
            //    EditDoctorInfoId = DoctorInfo.DoctorInfo.Id;
            //    NavManager.NavigateTo($"/doctor-infos/detail/{EditDoctorInfoId}");
            //}

            if (DoctorInfo?.DoctorInfo == null || DoctorInfo.DoctorInfo.Id == Guid.Empty)
            {
                EditDoctorInfoId = Guid.Empty;
            }
            else
            {
                EditDoctorInfoId = DoctorInfo.DoctorInfo.Id;
            }
        }

        public async Task GetUserInfoAsync()
        {
            if (EditUserId != Guid.Empty)
                UserInfo = await _userManagerService.GetWithNavigationProperties(EditUserId);
        }

        public async Task GetSpecialtiesAsync()
        {
            Specialties = await _specialtyService.GetListAsync();
        }

        public async Task GetServicesAsync()
        {
            var result = await _serviceService.GetListAsync();

            if (result.IsSuccess)
                Services = result.Data;
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);
        }

        public async Task GetDoctorWorkHours()
        {
            LoadEditDoctorWorkHours = await _doctorWorkHourService.GetListAsync(EditUserId);
        }

        public async Task CreateUpdateUserAsync()
        {
            bool isNoti = true;
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                CreateUpdateDoctorInfo.DoctorWorkHours = ObjectMapper.Map<List<DoctorWorkHourDto>, List<CreateUpdateDoctorWorKHourDto>>(EditDoctorWorkHours);
                CreateUpdateDoctorInfo.DoctorInfo.DoctorId = EditUserId;

                if (CreateUpdateDoctorInfo.DoctorWorkHours.Any(x => new TimeSpan(x.EndHour, x.EndMinute, 0) < new TimeSpan(x.StartHour, x.StartMinute, 0)))
                    throw new Exception("Validation fail");

                if (UploadImageFile != null)
                {
                    var files = new List<IBrowserFile>();
                    files.Add(UploadImageFile);
                    var fileIds = await _uploadService.UploadImages(files);
                    CreateUpdateDoctorInfo.DoctorInfo.ImageId = fileIds.FirstOrDefault();
                }

                if (EditUserId == Guid.Empty && EditDoctorInfoId == Guid.Empty)
                {
                    CreateUser.UserName = CreateUser.PhoneNumber;
                    CreateUser.Roles = new List<string>() { RoleClaimEnum.DOCTOR.ToString() };
                    CreateUser.DoctorInfo = CreateUpdateDoctorInfo.DoctorInfo;
                    CreateUser.DoctorWorkHours = CreateUpdateDoctorInfo.DoctorWorkHours;
                    CreateUser.SpecialtyIds = CreateUpdateDoctorInfo.SpecialtyIds;
                    CreateUser.ServiceIds = CreateUpdateDoctorInfo.ServiceIds;

                    UserDto createUser = await _userManagerService.CreateUserWithNavigationPropertiesAsync(CreateUser);

                    if (createUser != null)
                    {
                        EditUserId = createUser.Id;

                        UpdateUser = ObjectMapper.Map<UpdateUserDto>(CreateUser);

                        InitDoctorWorkHour();

                        await GetUserInfoAsync();
                    }
                }
                else if (EditUserId != Guid.Empty && EditDoctorInfoId == Guid.Empty)
                {
                    CreateUpdateDoctorInfo.DoctorInfo.DoctorId = EditUserId;
                    await _doctorInfoService.CreateAsync(CreateUpdateDoctorInfo);
                }
                else
                {
                    if (UserInfo.RoleNames.Any())
                        UpdateUser.Roles = UserInfo.RoleNames;

                    await _userManagerService.UpdateBasicInfoFromDoctorInfo(UpdateUser, EditUserId);
                    await _doctorInfoService.UpdateAsync(CreateUpdateDoctorInfo, EditDoctorInfoId);
                }

                await GetDoctorDetailAsync();
            }, (EditDoctorInfoId == Guid.Empty && EditUserId == Guid.Empty) ? ActionType.Create : ActionType.Update, isNoti);

            await Task.Yield();

            IsLoading = false;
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

        void OnEditSelectedSpecialties(object value)
        {
            List<Guid> selectedSpecialties = new List<Guid>();
            if (value != null)
                selectedSpecialties = ((IEnumerable<Guid>)value).ToList();

            CreateUpdateDoctorInfo.SpecialtyIds = selectedSpecialties;
        }

        void OnEditSelectedServices(object value)
        {
            List<Guid> selectedServices = new List<Guid>();
            if (value != null)
                selectedServices = ((IEnumerable<Guid>)value).ToList();

            CreateUpdateDoctorInfo.ServiceIds = selectedServices;
        }

        void InitDoctorWorkHour()
        {
            EditDoctorWorkHours = new List<DoctorWorkHourDto>();

            foreach (EDaysOfWeek dateOfWeek in Enum.GetValues(typeof(EDaysOfWeek)))
            {
                var curDayOfWeek = LoadEditDoctorWorkHours.FirstOrDefault(x => x.DaysOfWeek == dateOfWeek);
                if (curDayOfWeek != null)
                    EditDoctorWorkHours.Add(curDayOfWeek);
                else
                    EditDoctorWorkHours.Add(new DoctorWorkHourDto()
                    {
                        DoctorId = EditUserId,
                        DaysOfWeek = dateOfWeek,
                        Slot = 30,
                        StartTime = new DateTime(1, 1, 1, 7, 0, 0),
                        EndTime = new DateTime(1, 1, 1, 16, 0, 0),
                    });
            }
        }

        public async Task DeleteUser(Guid id)
        {
            IsLoading = true;

            await InvokeAsync(async () =>
            {
                await _userManagerService.DeleteAsync(id);
                NavManager.NavigateTo($"/doctor-infos");
            }, ActionType.Delete, true);

            await Task.Yield();
            IsLoading = false;
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteUser(id);
            }
        }
    }
}