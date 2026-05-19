using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Provinces;
using Application.QLDH_XML;
using Contract.Provinces;
using Contract.ProvinceServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/provinces/")]
    [Authorize]
    public class ProvinceController : IProvinceService
    {
        private ProvinceService _provinceService;
        public ProvinceController(ProvinceService provinceService)
        {
            _provinceService = provinceService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<ProvinceDto> CreateAsync(CreateUpdateProvinceDto input)
        {
            return await _provinceService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ProvinceDto> UpdateAsync(CreateUpdateProvinceDto input, Guid id)
        {
            return  await _provinceService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _provinceService.DeleteAsync(id);
        }



        [HttpGet]
        [Route("get-by-id/{id}")]
        [AllowAnonymous]
        public async Task<ProvinceDto> GetByIdAsync(Guid id)
        {
            return await _provinceService.GetByIdAsync(id);
        }


        [HttpGet]
        public async Task<List<ProvinceDto>> GetListAsync()
        {
            return await _provinceService.GetListAsync();
        }

        [HttpPost]
        [Route("filter")]
        [AllowAnonymous]
        public async Task<List<ProvinceDto>> GetListAsync(ProvinceFilterPagingDto filter)
        {
            return await _provinceService.GetListAsync(filter);
        }
    }
}