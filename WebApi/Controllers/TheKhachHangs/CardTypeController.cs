
using Application.TheKhachHangs;
using Contract;
using Contract.TheKhachHang;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/card-type/")]
    [Authorize]
    public class CardTypeController : ICardTypeService
    {
        private CardTypeService _cardTypeService;
        public CardTypeController(CardTypeService cardTypeService)
        {
            _cardTypeService = cardTypeService;
        }

        [HttpPost]
        public async Task<CardTypeDto> CreateAsync(CreateUpdateCardTypeDto input)
        {
            return await _cardTypeService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<CardTypeDto> UpdateAsync(CreateUpdateCardTypeDto input, int id)
        {
            return await _cardTypeService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _cardTypeService.DeleteAsync(id);
        }


        [HttpPost]
        [Route("filter")]
        public Task<ApiResponseBase<SearchResponseDto<CardTypeDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            return _cardTypeService.GetListAsync(filter);
        }
    }
}