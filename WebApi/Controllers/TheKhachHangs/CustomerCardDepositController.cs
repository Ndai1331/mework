
using Application.TheKhachHangs;
using Contract;
using Contract.TheKhachHang;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/customer-card-deposit/")]
    [Authorize]
    public class CustomerCardDepositController : ICustomerCardDepositService
    {
        private CustomerCardDepositService _CustomerCardDepositService;
        public CustomerCardDepositController(CustomerCardDepositService CustomerCardDepositService)
        {
            _CustomerCardDepositService = CustomerCardDepositService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<CustomerCardDepositDto>> CreateAsync(CreateUpdateCustomerCardDepositDto input)
        {
            return await _CustomerCardDepositService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<CustomerCardDepositDto>> UpdateAsync(CreateUpdateCustomerCardDepositDto input, int id)
        {
            return await _CustomerCardDepositService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _CustomerCardDepositService.DeleteAsync(id);
        }


        [HttpPost]
        [Route("filter")]
        public Task<ApiResponseBase<SearchResponseDto<CustomerCardDepositDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return _CustomerCardDepositService.GetListAsync(filter);
        }
    }
}