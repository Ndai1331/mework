using Contract;
using Contract.TheKhachHang;
using WebClient.RequestHttp;

namespace WebClient.Service.TheKhachHangs
{
    public class CustomerCardService : ICustomerCardService
    {
        public CustomerCardService()
        {

        }

        public async Task<ApiResponseBase<SearchResponseDto<CustomerCardDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<SearchResponseDto<CustomerCardDto>>>("customer-card/filter", filter);
        }

        public async Task<ApiResponseBase<CustomerCardDto>> CreateAsync(CreateUpdateCustomerCardDto input)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<CustomerCardDto>>("customer-card", input);
        }


        public async Task<ApiResponseBase<CustomerCardDto>> CheckExistByUserAsync(Guid userId)
        {
            return await RequestClient.GetAPIAsync<ApiResponseBase<CustomerCardDto>>($"customer-card/check-exist-by-user/{userId}");
        }

        public async Task<ApiResponseBase<CustomerCardDto>> UpdateAsync(CreateUpdateCustomerCardDto input, int id)
        {
            return await RequestClient.PutAPIAsync<ApiResponseBase<CustomerCardDto>>($"customer-card/{id}", input);
        }
        public async Task DeleteAsync(int id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"customer-card/{id}");
        }
    }
}