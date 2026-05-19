using Contract.Companies;
using Contract.CompanyServices;
using Core.Const;
using Core.Exceptions;
using Domain.Companies;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Companies;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Companys
{
    public class CompanyService : ServiceBase,ICompanyService,ITransientDependency
    {
       private readonly CompanyRepository _companyRepository;


        public CompanyService(CompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }


        public async Task<CompanyDto> CreateAsync(CreateUpdateCompanyDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);
            var company = ObjectMapper.Map<CreateUpdateCompanyDto, Company>(input);
            await _companyRepository.AddAsync(company);
            
            return ObjectMapper.Map<Company,CompanyDto>(company);
        }

      
        public async Task<CompanyDto> UpdateAsync(CreateUpdateCompanyDto input, int id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var item = await _companyRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var company = ObjectMapper.Map(input,item);
            await _companyRepository.UpdateAsync(company);
            return ObjectMapper.Map<Company,CompanyDto>(company);
        }

        public async Task DeleteAsync(int id)
        {
            var company = await _companyRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (company is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
           _companyRepository.Remove(company);
        }

        public async Task<List<CompanyDto>> GetListAsync()
        {
            var companys = await _companyRepository.GetQueryable().
                OrderBy(x=>x.ODX).ToListAsync();
            return ObjectMapper.Map<List<Company>, List<CompanyDto>>(companys);
        }

        public async Task<List<CompanyDto>> GetListAsync(CompanyFilterPagingDto filter)
        {
            var query = _companyRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.Code.Contains(filter.FilterText));

            if (filter.Take > 0)
                query = query.OrderBy(x => x.ODX).Skip(filter.Skip).Take(filter.Take);
            else
                query = query.OrderBy(x => x.ODX);

            var companys = await query.ToListAsync();
            return ObjectMapper.Map<List<Company>, List<CompanyDto>>(companys);
        }

        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }
    }
}