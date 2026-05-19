using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Countrys;
using Contract.CountryServices;
using WebClient.RequestHttp;

namespace WebClient.Service.Countrys
{
    public class CountryService : ICountryService
    {
        public CountryService()
        {
            
        }
        
        public async Task<List<CountryDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<CountryDto>>("countries");
        }

        public async Task<List<CountryDto>> GetListAsync(CountryFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<List<CountryDto>>("countries/filter", filter);
        }

        public async Task<CountryDto> CreateAsync(CreateUpdateCountryDto input)
        {
            return await RequestClient.PostAPIAsync<CountryDto>("countries", input);
        }

        public async Task<CountryDto> UpdateAsync(CreateUpdateCountryDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<CountryDto>($"countries/{id}" , input);
        }

        public async Task DeleteAsync(Guid id)
        { 
            await RequestClient.DeleteAPIAsync<Task>($"countries/{id}");
        }
    }
}