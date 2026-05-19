using Contract.Companies;
using Contract.CompanyServices;
using WebClient.RequestHttp;

namespace WebClient.Service.Companys
{
    public class CompanyService : ICompanyService
    {
        public CompanyService()
        {
            
        }
        
        public async Task<List<CompanyDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<CompanyDto>>("companies");
        }

        public async Task<List<CompanyDto>> GetListAsync(CompanyFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<List<CompanyDto>>("companies/filter", filter);
        }

        public async Task<CompanyDto> CreateAsync(CreateUpdateCompanyDto input)
        {
            return await RequestClient.PostAPIAsync<CompanyDto>("companies", input);
        }

        public async Task<CompanyDto> UpdateAsync(CreateUpdateCompanyDto input, int id)
        {
            return await RequestClient.PutAPIAsync<CompanyDto>($"companies/{id}" , input);
        }

        public async Task DeleteAsync(int id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"companies/{id}");
        }
    }
}