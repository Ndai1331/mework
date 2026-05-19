using Blazorise;
using Contract.Specialties;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using WebClient.Exceptions;
using WebClient.Setting;

namespace WebClient.Pages.Admin
{
    public partial class Specialty
    {
        public List<SpecialtyDto> Specialties = new List<SpecialtyDto>();
        public CreateUpdateSpecialtyDto NewSpecialty = new CreateUpdateSpecialtyDto();
        public CreateUpdateSpecialtyDto EditingSpecialty = new CreateUpdateSpecialtyDto();
        public Guid EditSpecialtyId { get; set; }
        [Inject]  IMessageService _messageService { get; set; }

        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "Specialty";
        public IEnumerable<string> Claims = new List<string>();
        public IBrowserFile? NewImageFile { get; set; }
        public IBrowserFile? EditingImageFile { get; set; }

        public Specialty()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {

            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Specialty"];
                    await GetSpecialties();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetSpecialties()
        {
            Specialties = await _specialtyService.GetListAsync();
        }

        public async Task CreateSpecialty()
        {
            await InvokeAsync(async () =>
            {
                if (NewImageFile is null)
                {
                    throw new FailedOperation(L["AppConfig.ImportLogoAndIcon"]);
                }

                var files = new List<IBrowserFile>();
                files.Add(NewImageFile);
                var fileIds = await _uploadService.UploadImages(files);
                NewSpecialty.ImageId = fileIds.FirstOrDefault();

                await _specialtyService.CreateAsync(input: NewSpecialty);
                HideNewModal();
                await GetSpecialties();
            }, ActionType.Create, true);
        }

        public async Task UpdateSpecialty()
        {
            await InvokeAsync(async () =>
            {
                if (EditingImageFile is null)
                {
                    if (EditingSpecialty.ImageId == null || EditingSpecialty.ImageId.Value == Guid.Empty)
                    {
                        throw new FailedOperation(L["AppConfig.ImportLogoAndIcon"]);
                    }
                }

                if (EditingImageFile is not null)
                {
                    var fileId = await _uploadService.UploadImage1(EditingImageFile);
                    EditingSpecialty.ImageId = fileId;
                }

                await _specialtyService.UpdateAsync(EditingSpecialty, EditSpecialtyId);
                HideEditModal();
                await GetSpecialties();
            },ActionType.Update,true);
            
        }

        public async Task DeleteSpecialty(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _specialtyService.DeleteAsync(id);
                HideEditModal();
                await GetSpecialties();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteSpecialty(id);
            }
        }

        public void ShowNewModal()
        {
            NewSpecialty = new CreateUpdateSpecialtyDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }

        public Task ShowEditingModal(SpecialtyDto specialty)
        {
            EditingSpecialty = new CreateUpdateSpecialtyDto();
            EditingSpecialty = ObjectMapper.Map<SpecialtyDto, CreateUpdateSpecialtyDto>(specialty);
            EditSpecialtyId = specialty.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        async Task OnChangeImageFileAtNewModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(async () =>
            {
                NewImageFile = null;
                NewImageFile = e.File;
                if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                    throw new FailedOperation(@L["FileSoBig"]);
            }, ActionType.UploadFile, false);
        }
        async Task OnChangeImageFileAtEditingModal(InputFileChangeEventArgs e)
        {
            await InvokeAsync(async () =>
            {
                EditingImageFile = null;
                EditingImageFile = e.File;
                if (e.File.Size > BlazorSetting.Document_FILE_LENGTH_LIMIT)
                    throw new FailedOperation(@L["FileSoBig"]);
            }, ActionType.UploadFile, false);
        }

    }
}