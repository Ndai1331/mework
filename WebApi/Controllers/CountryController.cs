using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Countrys;
using Contract.Countrys;
using Contract.CountryServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    
    [ApiController]
    [Route("api/countries/")]
    [Authorize]
    public class CountryController : ICountryService
    {
        private CountryService _countryService;
        public CountryController(CountryService countryService)
        {
            _countryService = countryService;
        }
        
        [HttpPost]
        public async Task<CountryDto> CreateAsync(CreateUpdateCountryDto input)
        {
            return await _countryService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<CountryDto> UpdateAsync(CreateUpdateCountryDto input, Guid id)
        {
            return  await _countryService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _countryService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<List<CountryDto>> GetListAsync()
        {
            return await _countryService.GetListAsync();
        }

        [HttpPost]
        [Route("filter")]
        public async Task<List<CountryDto>> GetListAsync(CountryFilterPagingDto filter)
        {
            return await _countryService.GetListAsync(filter);
        }
    }
}