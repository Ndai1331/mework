
using Application.TheKhachHangs;
using Contract;
using Contract.TheKhachHang;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/customer-card/")]
    [Authorize]
    public class CustomerCardController
    {
        private CustomerCardService _customerCardService;
        public CustomerCardController(CustomerCardService customerCardService)
        {
            _customerCardService = customerCardService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<CustomerCardDto>> CreateAsync(CreateUpdateCustomerCardDto input)
        {
            return await _customerCardService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<CustomerCardDto>> UpdateAsync(CreateUpdateCustomerCardDto input, int id)
        {
            return await _customerCardService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _customerCardService.DeleteAsync(id);
        }


        [HttpPost]
        [Route("filter")]
        public Task<ApiResponseBase<SearchResponseDto<CustomerCardDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return _customerCardService.GetListAsync(filter);
        }


        [HttpGet]
        [Route("check-exist-by-user/{userId}")]
        public Task<ApiResponseBase<CustomerCardDto>> CheckExistByUserAsync(Guid userId)
        {
            return _customerCardService.CheckExistByUserAsync(userId);
        }
    }
}