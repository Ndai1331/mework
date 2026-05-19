
using Application.TheKhachHangs;
using Contract;
using Contract.TheKhachHang;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/customer-card-payment/")]
    [Authorize]
    public class CustomerCardPaymentController : ICustomerCardPaymentService
    {
        private CustomerCardPaymentService _CustomerCardPaymentService;
        public CustomerCardPaymentController(CustomerCardPaymentService CustomerCardPaymentService)
        {
            _CustomerCardPaymentService = CustomerCardPaymentService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<CustomerCardPaymentDto>> CreateAsync(CreateUpdateCustomerCardPaymentDto input)
        {
            return await _CustomerCardPaymentService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<CustomerCardPaymentDto>> UpdateAsync(CreateUpdateCustomerCardPaymentDto input, int id)
        {
            return await _CustomerCardPaymentService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _CustomerCardPaymentService.DeleteAsync(id);
        }


        [HttpPost]
        [Route("filter")]
        public Task<ApiResponseBase<SearchResponseDto<CustomerCardPaymentDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return _CustomerCardPaymentService.GetListAsync(filter);
        }

        [HttpPost]
        [Route("export-excel")]
        public Task<ApiResponseBase<byte[]>> ExportExcel(FilterByDateTimeDto filter)
        {
            return _CustomerCardPaymentService.ExportExcel(filter);
        }
    }
}