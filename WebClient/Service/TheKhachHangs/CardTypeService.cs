using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract;
using Contract.TheKhachHang;
using WebClient.RequestHttp;

namespace WebClient.Service.TheKhachHangs
{
    public class CardTypeService : ICardTypeService
    {
        public CardTypeService()
        {

        }

        public async Task<ApiResponseBase<SearchResponseDto<CardTypeDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return await RequestClient.PostAPIAsync<ApiResponseBase<SearchResponseDto<CardTypeDto>>>("card-type/filter", filter);
        }

        public async Task<CardTypeDto> CreateAsync(CreateUpdateCardTypeDto input)
        {
            return await RequestClient.PostAPIAsync<CardTypeDto>("card-type", input);
        }

        public async Task<CardTypeDto> UpdateAsync(CreateUpdateCardTypeDto input, int id)
        {
            return await RequestClient.PutAPIAsync<CardTypeDto>($"card-type/{id}", input);
        }

        public async Task DeleteAsync(int id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"card-type/{id}");
        }

    }
}