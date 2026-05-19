using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.QuickBookings;
using Contract;
using Contract.QuickBookings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    
    [ApiController]
    [Route("api/quick-booking/")]
    [Authorize]
    public class QuickBookingController : IQuickBookingService
    {
        private readonly QuickBookingService _quickBookingService;
        public QuickBookingController(QuickBookingService quickBookingService)
        {
            _quickBookingService = quickBookingService;
        }
        [HttpPost]
        [Route("list")]
        public async Task<List<QuickBookingDto>> GetListAsync(BaseFilterByDateTimeDto input)
        {
            return await _quickBookingService.GetListAsync(input);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<QuickBookingDto> GetByIdAsync(Guid id)
        {
            return await _quickBookingService.GetByIdAsync(id);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<QuickBookingDto> CreateAsync(QuickBookingDto input)
        {
            if(input.UserId == Guid.Empty){
                input.UserId = null;
            } 
            return await _quickBookingService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<QuickBookingDto> UpdateAsync(QuickBookingDto input, Guid id)
        {
            return await _quickBookingService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
             await _quickBookingService.DeleteAsync(id);
        }

        [HttpPost]
        [Route("export-excel")]
        public async Task<ApiResponseBase<byte[]>> ExportExcel(BaseFilterByDateTimeDto filters)
        {
            return await _quickBookingService.ExportExcel(filters);
        }
    }
}