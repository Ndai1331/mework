using Contract;
using Contract.TheKhachHang;
using WebClient.RequestHttp;

namespace WebClient.Service.TheKhachHangs
{
    public class CustomerCardPaymentService : ICustomerCardPaymentService
    {
        public CustomerCardPaymentService()
        {

        }

        public async Task<ApiResponseBase<SearchResponseDto<CustomerCardPaymentDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<SearchResponseDto<CustomerCardPaymentDto>>>("customer-card-Payment/filter", filter);
        }

        public async Task<ApiResponseBase<CustomerCardPaymentDto>> CreateAsync(CreateUpdateCustomerCardPaymentDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<CustomerCardPaymentDto>>("customer-card-Payment", input);
        }

        public async Task<ApiResponseBase<CustomerCardPaymentDto>> UpdateAsync(CreateUpdateCustomerCardPaymentDto input, int id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<CustomerCardPaymentDto>>($"customer-card-Payment/{id}", input);
        }
        public async Task DeleteAsync(int id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"customer-card-Payment/{id}");
        }

        public async Task<ApiResponseBase<byte[]>> ExportExcel(FilterByDateTimeDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<byte[]>>("customer-card-payment/export-excel", filter);
        }

    }
}