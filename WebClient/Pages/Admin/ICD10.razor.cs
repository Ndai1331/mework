using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Blazorise;
using Contract;
using Contract.AppHistories;
using Contract.ICD10s;
using Core.Enum;
using Microsoft.AspNetCore.Components;
using Radzen;
using WebClient.LanguageResources;

namespace WebClient.Pages.Admin
{
    public partial class ICD10
    {
        public List<ICD10Dto> ICD10s = new List<ICD10Dto>();
        public CreateUpdateICD10Dto NewICD10 = new CreateUpdateICD10Dto();
        public CreateUpdateICD10Dto EditingICD10 = new CreateUpdateICD10Dto();
        public Guid EditICD10Id { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "ICD10";
        public IEnumerable<string> Claims = new List<string>();
        private BaseFilterPagingDto Filter = new BaseFilterPagingDto();
        public int DefaultPageSize { set; get; } = 20;
        public int TotalItem { set; get; } = 0;
        public bool IsLoading { get; set; } = true;

        public ICD10()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            Filter.Take = DefaultPageSize;
            if (firstRender)
            {
                IsLoading = true;
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["ICD10"];
                    await GetICD10s();
                    StateHasChanged();
                }, ActionType.LoadData, false);
                IsLoading = false;
            }
        }

        public async Task GetICD10s(LoadDataArgs? args = null)
        {

           IsLoading = true;
            if (args != null)
            {
                DefaultPageSize = args.Top ?? 20;
                Filter.Skip = args.Skip ?? 0;
                Filter.Take = args.Top ?? DefaultPageSize;

                if (args.Filters != null)
                {
                    Filter.FilterText = null;

                    foreach (var filter in args.Filters)
                    {
                        if (nameof(Filter.Name) == filter.Property)
                            Filter.Name = (string)filter.FilterValue;

                        if (nameof(Filter.Code) == filter.Property)
                            Filter.Code = (string)filter.FilterValue;
                    }
                }
            }

            var result = await _icd10Service.GetListAsync(Filter);
            await Task.Yield();

            if (result.IsSuccess == true)
            {
                ICD10s = result.Data.Result;
                TotalItem = result.Data.TotalItem;
            }
            else
                NotifyMessage(NotificationSeverity.Error, result.Message, 2000);

            IsLoading = false;

        }

        public async Task CreateICD10()
        {
            await InvokeAsync(async () =>
            {
                await _icd10Service.CreateAsync(input: NewICD10);
                HideNewModal();
                await GetICD10s();
            }, ActionType.Create, true);
        }

        public async Task UpdateICD10()
        {
            await InvokeAsync(async () =>
            {
                await _icd10Service.UpdateAsync(EditingICD10, EditICD10Id);
                HideEditModal();
                await GetICD10s();
            },ActionType.Update,true);
            
        }

        public async Task DeleteICD10(Guid id)
        {
            await InvokeAsync(async () =>
            {
                await _icd10Service.DeleteAsync(id);
                HideEditModal();
                await GetICD10s();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(Guid id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteICD10(id);
            }
        }

        public void ShowNewModal()
        {
            NewICD10 = new CreateUpdateICD10Dto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(ICD10Dto icd10)
        {
            EditingICD10 = new CreateUpdateICD10Dto();
            EditingICD10 = ObjectMapper.Map<ICD10Dto, CreateUpdateICD10Dto>(icd10);
            EditICD10Id = icd10.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}