using Contract.Countrys;
using Contract.CountryServices;
using Core.Const;
using Core.Exceptions;
using Domain.Countrys;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Countrys;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.Countrys
{
    public class CountryService : ServiceBase,ICountryService,ITransientDependency
    {
       private readonly CountryRepository _countryRepository;


        public CountryService(CountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }


        public async Task<CountryDto> CreateAsync(CreateUpdateCountryDto input)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var country = ObjectMapper.Map<CreateUpdateCountryDto, Country>(input);
            await _countryRepository.AddAsync(country);
            
            return ObjectMapper.Map<Country,CountryDto>(country);
        }

      
        public async Task<CountryDto> UpdateAsync(CreateUpdateCountryDto input, Guid id)
        {
            (input.Name, input.Code) = TrimText(input.Name, input.Code);

            var item = await _countryRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            var country = ObjectMapper.Map(input,item);
            await _countryRepository.UpdateAsync(country);
            return ObjectMapper.Map<Country,CountryDto>(country);
        }

        public async Task DeleteAsync(Guid id)
        {
            var country = await _countryRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (country is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
           _countryRepository.Remove(country);
        }

        public async Task<List<CountryDto>> GetListAsync()
        {
            var countrys = await _countryRepository.GetQueryable().
                OrderBy(x=>x.ODX).ToListAsync();
            return ObjectMapper.Map<List<Country>, List<CountryDto>>(countrys);
        }

        public async Task<List<CountryDto>> GetListAsync(CountryFilterPagingDto filter)
        {
            var query = _countryRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.Code.Contains(filter.FilterText));

            if (filter.Take > 0)
                query = query.OrderBy(x => x.ODX).Skip(filter.Skip).Take(filter.Take);
            else
                query = query.OrderBy(x => x.ODX);

            var countrys = await query.ToListAsync();
            return ObjectMapper.Map<List<Country>, List<CountryDto>>(countrys);
        }

        private (string Name, string? Code) TrimText(string name, string code)
        {
            return (name.Trim(), code?.Trim().ToUpper());
        }
    }
}