using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.BloodTypes;
using Contract.BloodTypes;
using Contract.BloodTypeServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    
    [ApiController]
    [Route("api/bloodType/")]
    [Authorize]
    public class BloodTypeController : IBloodTypeService
    {
        private BloodTypeService _bloodTypeService;
        public BloodTypeController(BloodTypeService bloodTypeService)
        {
            _bloodTypeService = bloodTypeService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<BloodTypeDto> CreateAsync(CreateUpdateBloodTypeDto input)
        {
            return await _bloodTypeService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<BloodTypeDto> UpdateAsync(CreateUpdateBloodTypeDto input, Guid id)
        {
            return  await _bloodTypeService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _bloodTypeService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<List<BloodTypeDto>> GetListAsync()
        {
            return await _bloodTypeService.GetListAsync();
        }
    }
}