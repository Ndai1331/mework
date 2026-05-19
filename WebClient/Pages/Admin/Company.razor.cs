using Blazorise;
using Contract.Companies;
using Core.Enum;
using Microsoft.AspNetCore.Components;

namespace WebClient.Pages.Admin
{
    public partial class Company
    {
        public List<CompanyDto> Companys = new List<CompanyDto>();
        public CreateUpdateCompanyDto NewCompany = new CreateUpdateCompanyDto();
        public CreateUpdateCompanyDto EditingCompany = new CreateUpdateCompanyDto();
        public int EditCompanyId { get; set; }
         [Inject]  IMessageService _messageService { get; set; }


        public Modal CreateModal;
        public Modal EditingModal;
        public string HeaderTitle = "Company";
        public IEnumerable<string> Claims = new List<string>();

        public Company()
        {
        }
        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await InvokeAsync(async () =>
                {
                    HeaderTitle = L["Company"];
                    await GetCompanys();
                    StateHasChanged();
                }, ActionType.LoadData, false);
            }
        }

        public async Task GetCompanys()
        {
            Companys = await _companyService.GetListAsync();
        }

        public async Task CreateCompany()
        {
            NewCompany.CreatedBy = await GetUserIdAsync();
            await InvokeAsync(async () =>
            {
                await _companyService.CreateAsync(input: NewCompany);
                HideNewModal();
                await GetCompanys();
            }, ActionType.Create, true);
        }

        public async Task UpdateCompany()
        {
            await InvokeAsync(async () =>
            {
                await _companyService.UpdateAsync(EditingCompany, EditCompanyId);
                HideEditModal();
                await GetCompanys();
            },ActionType.Update,true);
            
        }

        public async Task DeleteCompany(int id)
        {
            await InvokeAsync(async () =>
            {
                await _companyService.DeleteAsync(id);
                HideEditModal();
                await GetCompanys();
            },ActionType.Delete,true);
            
        }

        public async Task ShowConfirmMessage(int id)
        {
            if (await _messageService.Confirm(L["Confirmation.Message"], L["Confirmation"]))
            {
                await DeleteCompany(id);
            }
        }

        public void ShowNewModal()
        {
            NewCompany = new CreateUpdateCompanyDto();
            CreateModal.Show();
        }

        public void HideNewModal()
        {
            CreateModal.Hide();
        }


        public Task ShowEditingModal(CompanyDto company)
        {
            EditingCompany = new CreateUpdateCompanyDto();
            EditingCompany = ObjectMapper.Map<CompanyDto, CreateUpdateCompanyDto>(company);
            EditCompanyId = company.Id;
            return EditingModal.Show();
        }

        public void HideEditModal()
        {
            EditingModal.Hide();
        }
        
        
      
    }
}