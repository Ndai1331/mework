using Contract;
using Contract.TheKhachHang;
using Core.Const;
using Core.Exceptions;
using Domain.TheKhacHang;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BMIs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.TheKhachHangs
{
    public class CardTypeService : ServiceBase, ICardTypeService, ITransientDependency
    {
        private readonly CardTypeRepository _cardTypeRepository;


        public CardTypeService(CardTypeRepository CardTypeRepository)
        {
            _cardTypeRepository = CardTypeRepository;
        }


        public async Task<CardTypeDto> CreateAsync(CreateUpdateCardTypeDto input)
        {
            var CardType = ObjectMapper.Map<CreateUpdateCardTypeDto, CardType>(input);
            CardType.CreatedBy = input.CreatedBy;
            await _cardTypeRepository.AddAsync(CardType);

            return ObjectMapper.Map<CardType, CardTypeDto>(CardType);
        }


        public async Task<CardTypeDto> UpdateAsync(CreateUpdateCardTypeDto input, int id)
        {
            var item = await _cardTypeRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var CardType = ObjectMapper.Map(input, item);
            CardType.ModifiedBy = input.UpdatedBy;
            CardType.ModifiedDate = DateTime.Now;
            await _cardTypeRepository.UpdateAsync(CardType);
            return ObjectMapper.Map<CardType, CardTypeDto>(CardType);
        }

        public async Task DeleteAsync(int id)
        {
            var CardType = await _cardTypeRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (CardType is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _cardTypeRepository.Remove(CardType);

        }


        public async Task<ApiResponseBase<SearchResponseDto<CardTypeDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            ApiResponseBase<SearchResponseDto<CardTypeDto>> result = new ApiResponseBase<SearchResponseDto<CardTypeDto>>();
            try
            {
                result.Data = new SearchResponseDto<CardTypeDto>();

                var cardTypes = _cardTypeRepository
                    .GetQueryable()
                    .AsQueryable()
                    .Where(x =>
                        (string.IsNullOrEmpty(filter.FilterText) ? 1 == 1 : (
                        x.Description.Contains(filter.FilterText) ||
                        x.Name.Contains(filter.FilterText) ||
                        x.No.Contains(filter.FilterText)))
                    &&
                    (filter.IntId.HasValue ? x.Id == filter.IntId : 1 == 1)
                    &&
                    (string.IsNullOrEmpty(filter.Name) ? 1 == 1 : (
                                x.Name.Contains(filter.Name)))

                                && (string.IsNullOrEmpty(filter.No) ? 1 == 1 : (
                                x.No.Contains(filter.No)))

                                && (string.IsNullOrEmpty(filter.Description) ? 1 == 1 : (
                                x.Description.Contains(filter.Description)))


                                );

                result.Data.TotalItem = cardTypes.Count();

                if (filter.Take > 0)
                    cardTypes = cardTypes.OrderBy(x => x.CreatedDate).Skip(filter.Skip).Take(filter.Take);

                var data = ObjectMapper.Map<List<CardType>, List<CardTypeDto>>(await cardTypes.ToListAsync());
                result.Data.Result = data;
                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;

        }
    }
}