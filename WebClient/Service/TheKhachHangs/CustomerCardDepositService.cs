using Contract;
using Contract.TheKhachHang;
using WebClient.RequestHttp;

namespace WebClient.Service.TheKhachHangs
{
    public class CustomerCardDepositService : ICustomerCardDepositService
    {
        public CustomerCardDepositService()
        {

        }

        public async Task<ApiResponseBase<SearchResponseDto<CustomerCardDepositDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<SearchResponseDto<CustomerCardDepositDto>>>("customer-card-deposit/filter", filter);
        }

        public async Task<ApiResponseBase<CustomerCardDepositDto>> CreateAsync(CreateUpdateCustomerCardDepositDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<CustomerCardDepositDto>>("customer-card-deposit", input);
        }

        public async Task<ApiResponseBase<CustomerCardDepositDto>> UpdateAsync(CreateUpdateCustomerCardDepositDto input, int id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<CustomerCardDepositDto>>($"customer-card-deposit/{id}", input);
        }
        public async Task DeleteAsync(int id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"customer-card-deposit/{id}");
        }

    }
}