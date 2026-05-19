using Blazorise;
using Contract.Companies;
using Contract.Departments;
using Contract.Identity.RoleManager;
using Contract.Identity.UserManager;
using Contract.Positions;
using Core.Enum;
using Domain.DocumentFiles;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Radzen;
using WebClient.Exceptions;
using WebClient.Helper;
using WebClient.Service.JS;
using WebClient.Setting;
namespace WebClient.Pages.Admin
{
    public partial class UserManager
    {
        [Inject] IConfiguration _configuration { get; set; }
        [Inject] IMessageService _messageService { get; set; }
        public List<UserWithNavigationPropertiesDto> Users { get; set; } = new List<UserWithNavigationPropertiesDto>();
        public CreateUserDto NewUser { get; set; } = new CreateUserDto();
        public CreateUserDto UserExcel { get; set; } = new CreateUserDto();
        public UpdateUserDto EditingUser { get; set; } = new UpdateUserDto();
        public List<RoleDto> Roles = new List<RoleDto>();
        public List<string> RoleNames = new List<string>();
        public List<string> SelectedRoles = new List<string>();
        
        
        public List<PositionDto> Positions { get; set; } = new List<PositionDto>();
        public Guid? SelectedPositionId { get; set; }
        public IEnumerable<DepartmentDto> HierarchicalDepartments { get; set; } = new List<DepartmentDto>();
        public List<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();

        public IEnumerable<object> SelectedDepartments = new List<DepartmentDto>();

        public int? SelectedCompanyId { get; set; }
        public List<CompanyDto> Companies { get; set; } = new List<CompanyDto>();


        public Guid EditingUserId { get; set; }

        public Modal CreateModal = new Modal();
        public Modal EditingModal = new Modal();
        public Modal ImportFileModal = new Modal();
       
        public IBrowserFile? EnclosedFile { get; set; }
        private IBrowserFile SignImageFile { get; set; }

        public UserValidatorExcel UserValidatorExcel { get; set; } = new UserValidatorExcel();
        public string QRCodeImage { get; set; }
        public string HeaderTitle = "User";
        public bool IsLoading { get; set; } = true;
        public bool TriggeredWithoutFile { get; set; } = false;
        
        

        public UserManager()
        {
        }


        protected override async Task OnInitializedAsync()
        {
        
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    await GetUsers();
                    await GetRoles();
                    await GetCompanies();
                    await GetPositions();
                    await GetDepartments();
                    IsLoading = false;
                    StateHasChanged();
                }, ActionType.LoadData, false);


            }
        }
        public async Task GetCompanies()
        {
            Companies = await _companyService.GetListAsync();
        }

        public async Task GetPositions()
        {
            Positions = await _positionService.GetListAsync();
        }

        public async Task GetDepartments()
        {
            Departments = await _departmentService.GetListAsync();
            HierarchicalDepartments = Departments;
            foreach (var item in HierarchicalDepartments)
            {
                var childDepartments = 
                    HierarchicalDepartments.Where(x => x.ParentCode == item.Id).ToList();
                item.ChildDepartment = childDepartments;
            }
            HierarchicalDepartments = HierarchicalDepartments.Where(x => x.ParentCode == null);
            
        }
        
        public async Task GetUsers()
        {
            Users = await _userManagerService.GetListWithNavigationAsync();
        }

        public async Task GetRoles()
        {
            Roles = await _roleManagerService.GetListAsync();
            RoleNames = Roles.Select(x => x.Name).ToList();
        }

        public async Task CreateUser()
        {
            await InvokeAsync(async () =>
            {
                NewUser.UserName = NewUser.PhoneNumber;
                NewUser.PositionId = SelectedPositionId;
                NewUser.CompanyId = SelectedCompanyId;
                if (SignImageFile != null)
                {
                    var uploadedFile = await _uploadService.UploadUserSignImage(SignImageFile);
                    NewUser.SignImgageUrl = uploadedFile.URL;
                }
                NewUser.DepartmentIds = (SelectedDepartments.OfType<DepartmentDto>())
                    .Where(x=>x.ChildDepartment.Count == 0)
                    .Select(x=>x.Id).ToList();
                await _userManagerService.CreateUserWithNavigationPropertiesAsync(NewUser);
                HideNewModal();
                await GetUsers();
                SignImageFile = null;
            }, ActionType.Create, true);
        }

        public async Task UpdateUser()
        {
            try{
                await InvokeAsync(async () =>
            {
                EditingUser.UserName = EditingUser.PhoneNumber;
                EditingUser.PositionId = SelectedPositionId;
                EditingUser.CompanyId = SelectedCompanyId;


                if (SignImageFile != null)
                {
                    var uploadedFile = await _uploadService.UploadUserSignImage(SignImageFile);
                    EditingUser.SignImgageUrl = uploadedFile.URL;
                }

                EditingUser.DepartmentIds = (SelectedDepartments.OfType<DepartmentDto>())
                    .Where(x=>x.ChildDepartment.Count == 0)
                    .Select(x=>x.Id).ToList();
                
                await _userManagerService.UpdateUserWithNavigationPropertiesAsync(EditingUser, EditingUserId);
                await GetUsers();
                SignImageFile = null;
                await HideEditingModal();
                
            }, ActionType.Update, true);
            }
            catch(Exception ex){
                await _messageService.Error(L["Error"], L["Error"]);

            }
        }

        public async Task DeleteUser(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _userManagerService.DeleteAsync(id);
                await GetUsers();
            },ActionType.Delete,true );
        }
        
        
        public async Task ShowConfirmMessage(Guid id)
        {
            if ( await _messageService.Confirm( L["Confirmation.Message"], L["Confirmation"] ) )
            {
                await DeleteUser(id);
            }
        }


        public void ShowNewModal()
        {
            NewUser = new CreateUserDto();
            SelectedRoles = new List<string>();
            SelectedPositionId = null;
            SelectedCompanyId = null;
            SelectedDepartments = new List<DepartmentDto>();

            CreateModal.Show();
        }
        public async Task PushNotificationTest()
        {
            //var savedToken = await localStorage.GetItemAsync<string>("firebase-token");
            //List<string> tokens = new List<string>();
            //tokens.Add(savedToken);
            //_fcmHelper.SendFireBaseNotification(tokens, new
            //{
            //    notification = new {title = "test", body = "day la body"},
            //});
        }

        public Task ShowImportExcelFileModal()
        {
            EnclosedFile = null;
            UserExcel = new CreateUserDto();
            UserValidatorExcel = new UserValidatorExcel();
            TriggeredWithoutFile = false;
            return ImportFileModal.Show();
        }

        public void HideImportExcelFileModal()
        {
            ImportFileModal.Hide();
        }

        public void HideNewModal()
        {
            NewUser = new CreateUserDto();
            CreateModal.Hide();
        }
        
        public async Task DownloadQRCode(UserWithNavigationPropertiesDto userWithNavigationPropertiesDto)
        {
            QRCodeImage = FileHelper.GenerateQRCode($"{_configuration["WebClient:BaseUrl"]}review/public-review-doctor/{userWithNavigationPropertiesDto.User.Id}");
            await JS.InvokeVoidAsync("downloadQRCode", QRCodeImage, userWithNavigationPropertiesDto.User.FullName);
        }

        public void ShowEditingModal(UserWithNavigationPropertiesDto userWithNavigationPropertiesDto)
        {
            
            UpdateSelectedDepartments(userWithNavigationPropertiesDto);
            
            EditingUser = new UpdateUserDto();
            SelectedRoles = new List<string>();
            SelectedPositionId = null;
            SelectedCompanyId = null;

            SelectedRoles = userWithNavigationPropertiesDto.RoleNames;
            SelectedPositionId = userWithNavigationPropertiesDto.Position?.Id;
            SelectedCompanyId = userWithNavigationPropertiesDto.Company?.Id;
            EditingUserId = userWithNavigationPropertiesDto.User.Id;
            QRCodeImage = FileHelper.GenerateQRCode($"{_configuration["WebClient:BaseUrl"]}public-review-doctor/{EditingUserId}");

            EditingUser = ObjectMapper.Map<UserDto, UpdateUserDto>(userWithNavigationPropertiesDto.User);
            EditingUser.Roles = userWithNavigationPropertiesDto.RoleNames;
            EditingModal.Show();
        }

        private void UpdateSelectedDepartments(UserWithNavigationPropertiesDto userWithNavigationPropertiesDto)
        {
            var tempt = new List<DepartmentDto>();
            foreach (var item in userWithNavigationPropertiesDto.Departments)
            {
                tempt.Add(Departments.FirstOrDefault(x => x.Id == item.Id));
            }

            SelectedDepartments = tempt;
        }


        public BadgeStyle ChooseColorByNumber(int i)
        {
            
            
            switch (i)
            {
                case 1:
                {
                    return BadgeStyle.Info;
                }
                case 2:
                {
                    return BadgeStyle.Primary;
                }
                case 3:
                {
                    return BadgeStyle.Success;
                }
                case 4:
                {
                    return BadgeStyle.Light;
                }
                default:
                {
                    return BadgeStyle.Danger;
                }
            }
        }

  


        void OnEditSelectedRoles(object value)
        {
            var selectedRoles = ((IEnumerable<string>) value).ToList();
            EditingUser.Roles = selectedRoles;
        }

        void OnCreateSelectedRoles(object value)
        {
            var selectedRoles = ((IEnumerable<string>) value).ToList();
            NewUser.Roles = selectedRoles;
        }

        public Task HideEditingModal()
        {
            return EditingModal.Hide();
        }

        async Task ShowLoading()
        {
            IsLoading = true;

            await Task.Yield();

            IsLoading = false;
        }

        public async Task OnChangeFile(InputFileChangeEventArgs e)
        {
            EnclosedFile = e.GetMultipleFiles().FirstOrDefault();
        }

        public async Task ImportUserDataOfExcel()
        {
            if (EnclosedFile!= null)
            {
                TriggeredWithoutFile = false;
                await InvokeAsync(async () =>
                {
                    var fileDto = await _uploadService.UploadExcelFileOfUsers(EnclosedFile);
                    UserValidatorExcel = await _userManagerService.CreateUsersFromCSVFileAndDefineRoles(fileDto);
                    if (UserValidatorExcel.IsSuccessful)
                    {
                        HideImportExcelFileModal();
                        await GetUsers();
                    }
                    else
                    {
                        throw new FailedOperation("");
                    }

                }, ActionType.UploadFile, true);
            }
            else
            {
                TriggeredWithoutFile = true;
            }
        }

        public async Task DownloadExcelSampleFileOfUser()
        {
            string pathBase = Path.Combine(_webHostEnvironment.WebRootPath,@"excels\userExcelSample\sample.csv");
            var bytes = await FileHelper.GetBytesOfExcelFile(pathBase);
            await _downloadFile.DownloadFileAsync(bytes,"csv","sample");
        }

        public async Task DownloadInstructionFileOfCreatingUser()
        {
            string pathBase = Path.Combine(_webHostEnvironment.WebRootPath,@"excels\userExcelSample\instruction.csv");
            var bytes = await FileHelper.GetBytesOfExcelFile(pathBase);
            await _downloadFile.DownloadFileAsync(bytes,"csv","instruction");
        }
        
        void PickedColumnsChanged(DataGridPickedColumnsChangedEventArgs<UserWithNavigationPropertiesDto> args)
        {
        
        }

        private async void UploadSignImageFiles(IBrowserFile file)
        {
            await InvokeAsync(
                async () =>
                {
                    SignImageFile = null;
                    if (file.Size > BlazorSetting.Avatar_LENGTH_LIMIT)
                    {
                        throw new FailedOperation(@L["FileSoBig"]);
                    }

                    SignImageFile = file;
                },
                ActionType.UploadFile
            );
        }

        async void ExportData()
        {
            //var rows = new List<UserWithNavigationPropertiesDto>();
            //foreach (var item in UserWithNavigationPropertiesDto)
            //{
            //    rows.Add(new DocumentFileRowExcel()
            //    {
            //        Id = item.File.Id.ToString(),
            //        IsSentFile = item.IsSentFile ? "Đã gữi" : "Chưa gữi",
            //        Name = item.File.Name,
            //        Code = item.File.Code,
            //        StorageCode = item.File.StorageCode,
            //        IssuingAgency = item.IssuingAgency.Name,
            //        DocumentType = item.DocumentType.Name,
            //        PublicationDate = $"{item.File.PublicationDate:dd/MM/yyyy}",
            //        CreationDate = $"{item.File.CreationDate:dd/MM/yyyy}",
            //    });
            //}

            //var bytes = ExportHelper.GenerateDocumentExcelBytes(rows, L, typeof(DocumentFileRowExcel));
            //await _downloadFile.DownloadFileAsync(bytes, "xlsx", "User");
        }















    }
}