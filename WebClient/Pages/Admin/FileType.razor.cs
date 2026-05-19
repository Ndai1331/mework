using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blazorise;
using Contract.DocumentTypes;
using Core.Enum;
using Core.Extension;
using Microsoft.AspNetCore.Components;
using Radzen;
using WebClient.LanguageResources;

namespace WebClient.Pages.Admin
{
    public partial class FileType
    {
        public List<DocumentTypeDto> HierarchicalTypes = new List<DocumentTypeDto>();
        public List<DocumentTypeDto> Types = new List<DocumentTypeDto>();

        
        public CreateUpdateDocumentTypeDto NewDocumentType = new CreateUpdateDocumentTypeDto();
        public CreateUpdateDocumentTypeDto EditingDocumentType = new CreateUpdateDocumentTypeDto();
        public Guid EditingFileTypeId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "File Type";

        public IEnumerable<string> Claims = new List<string>();

        public DocumentTypeDto SelectedDocumentType = new DocumentTypeDto();


        public FileType()
        {
            
        }
        
       

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["FileType"];
                    await GetFileTypes();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetFileTypes()
        {
            HierarchicalTypes = await _documentTypeService.GetListAsync();

            Types = HierarchicalTypes.Clone();
            foreach (var item in HierarchicalTypes)
            {
                var childTypes = 
                    HierarchicalTypes.Where(x => x.ParentCode == item.Id).ToList();
                item.ChildTypes = childTypes;
            }

            HierarchicalTypes = HierarchicalTypes.Where(x => x.ParentCode == null).ToList();

        }



        
        

        public async Task CreateFileType()
        {
            await InvokeAsync(async () =>
            {
                await _documentTypeService.CreateAsync(input: NewDocumentType);
                HideNewModal();
                await GetFileTypes();
            }, ActionType.Create, true);
        }

        public async Task UpdateFileType()
        {
            await InvokeAsync(async () =>
            {
                await _documentTypeService.UpdateAsync(EditingDocumentType, EditingFileTypeId);
                HideEditModal();    
                await GetFileTypes();
            },ActionType.Update,true);
            
        }

        public async Task DeleteFileType(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _documentTypeService.DeleteAsync(id);
                HideEditModal();
                await GetFileTypes();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(object value)
        {
            var department = (DocumentTypeDto)value;

            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteFileType(department.Id);
            }
        }

        public void ShowNewModal()
        {
            NewDocumentType = new CreateUpdateDocumentTypeDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }

        public Task ShowEditingModal(object value)
        {
            var department = (DocumentTypeDto)value;

            EditingDocumentType = new CreateUpdateDocumentTypeDto();
            EditingDocumentType = ObjectMapper.Map<DocumentTypeDto, CreateUpdateDocumentTypeDto>(department);
            EditingFileTypeId = department.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        

        void OnChangeNewFileType(TreeEventArgs args)
        {
            var department = (DocumentTypeDto) args.Value;
            NewDocumentType.ParentCode = department.Id;
        }
       
        void OnChangeUpdateFileType(TreeEventArgs args)
        {
            
            var department = (DocumentTypeDto) args.Value;
            
            if (EditingFileTypeId != department.Id)
            {
                if (IsChildOfAssignmentFileType(EditingFileTypeId,department))
                {
                    NotifyMessage(NotificationSeverity.Warning, "You can't choose its child",4000);
                }
                else
                {
                    EditingDocumentType.ParentCode = department.Id;
                }
            }
        }


        bool IsChildOfAssignmentFileType(Guid assignmentId,DocumentTypeDto dto)
        {
            var childFileTypes = new List<DocumentTypeDto>();
            var department = Types.FirstOrDefault(x => x.Id == assignmentId);
            GetAllChildOfFileType(childFileTypes, department);

            var item = childFileTypes.FirstOrDefault(x => x.Id == dto.Id);

            if (item != null) return true;

            return false;

        }       

        void GetAllChildOfFileType(List<DocumentTypeDto> childs,DocumentTypeDto dto)
        {
            var items = Types.Where(x => x.ParentCode == dto.Id);
            childs.AddRange(items);
            foreach (var item in items)
            {
                GetAllChildOfFileType(childs, item);
            }
            
        }
    }
}