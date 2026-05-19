using Application.Companys;
using Contract.Companies;
using Contract.CompanyServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/companies/")]
    [Authorize]
    public class CompanyController : ICompanyService
    {
        private CompanyService _companyService;
        public CompanyController(CompanyService companyService)
        {
            _companyService = companyService;
        }
        
        [HttpPost]
        public async Task<CompanyDto> CreateAsync(CreateUpdateCompanyDto input)
        {
            return await _companyService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<CompanyDto> UpdateAsync(CreateUpdateCompanyDto input, int id)
        {
            return  await _companyService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _companyService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<List<CompanyDto>> GetListAsync()
        {
            return await _companyService.GetListAsync();
        }

        [HttpPost]
        [Route("filter")]
        public async Task<List<CompanyDto>> GetListAsync(CompanyFilterPagingDto filter)
        {
            return await _companyService.GetListAsync(filter);
        }
    }
}