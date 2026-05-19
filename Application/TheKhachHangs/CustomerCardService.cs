using Contract;
using Contract.TheKhachHang;
using Core.Const;
using Core.Exceptions;
using Domain.TheKhacHang;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BMIs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.TheKhachHangs
{
    public class CustomerCardService : ServiceBase, ICustomerCardService, ITransientDependency
    {
        private readonly CustomerCardRepository _customerCardRepository;


        public CustomerCardService(CustomerCardRepository customerCardRepository)
        {
            _customerCardRepository = customerCardRepository;
        }


        public async Task<ApiResponseBase<CustomerCardDto>> CheckExistByUserAsync(Guid userId)
        {
            ApiResponseBase<CustomerCardDto> result = new ApiResponseBase<CustomerCardDto>();
            try
            {
                var cardExist = await _customerCardRepository.GetListAsync(x => x.UserId == userId);
                if (cardExist is not null && cardExist.Count > 0)
                {
                    if (cardExist.Count(x => x.CardExpiredDate > DateTime.Now) > 0)
                    {
                        result.Data = ObjectMapper.Map<CustomerCard, CustomerCardDto>(cardExist.FirstOrDefault(x => x.CardExpiredDate > DateTime.Now));
                        result.Message = "Khách hàng đã có thẻ và còn hạn, không thể tạo thẻ";
                    }
                    else
                    {
                        result.Data = ObjectMapper.Map<CustomerCard, CustomerCardDto>(cardExist.FirstOrDefault(x => x.CardExpiredDate >= DateTime.Now));
                    }
                }
                else
                {
                    result.Data = null;
                    result.Message = "Khách hàng không có thẻ";
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ApiResponseBase<CustomerCardDto>> CreateAsync(CreateUpdateCustomerCardDto input)
        {
            ApiResponseBase<CustomerCardDto> result = new ApiResponseBase<CustomerCardDto>();
            try
            {
                var cardCodeExist = await _customerCardRepository.FirstOrDefaultAsync(x => (x.Code == input.Code) || (x.No == input.No));
                if (cardCodeExist is not null)
                {
                    result.Message = "Mã hoặc số thẻ đã tồn tại";
                    return result;
                }

                var cardExist = await _customerCardRepository.GetListAsync(x => x.UserId == input.UserId);
                if (cardExist.Count > 0)
                {
                    foreach (var card in cardExist.Where(x => x.IsActive))
                    {
                        card.IsActive = false;
                        await _customerCardRepository.UpdateAsync(card);
                    }
                }

                var customerCard = ObjectMapper.Map<CreateUpdateCustomerCardDto, CustomerCard>(input);
                await _customerCardRepository.AddAsync(customerCard);

                result.Data = ObjectMapper.Map<CustomerCard, CustomerCardDto>(customerCard);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }


        public async Task<ApiResponseBase<CustomerCardDto>> UpdateAsync(CreateUpdateCustomerCardDto input, int id)
        {
            ApiResponseBase<CustomerCardDto> result = new ApiResponseBase<CustomerCardDto>();
            try
            {
                var item = await _customerCardRepository.FirstOrDefaultAsync(x => (x.Id != id && x.Code == input.Code) || (x.Id != id && x.No == input.No));
                if (item is not null)
                {
                    result.Message = "Mã hoặc số thẻ đã tồn tại";
                    return result;
                }

                var customerCard = ObjectMapper.Map(input, item);
                await _customerCardRepository.UpdateAsync(customerCard);
                result.Data = ObjectMapper.Map<CustomerCard, CustomerCardDto>(customerCard);

            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task DeleteAsync(int id)
        {
            var customerCard = await _customerCardRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (customerCard is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _customerCardRepository.Remove(customerCard);
        }

        public async Task<ApiResponseBase<SearchResponseDto<CustomerCardDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            ApiResponseBase<SearchResponseDto<CustomerCardDto>> result = new ApiResponseBase<SearchResponseDto<CustomerCardDto>>();

            try
            {
                result.Data = new SearchResponseDto<CustomerCardDto>();

                var customerCards = _customerCardRepository
                    .GetQueryable()
                    .Include(x => x.Company)
                    .Include(x => x.CardType)
                    .Include(x => x.User)
                    .AsQueryable()
                    .Where(x =>
                        (string.IsNullOrEmpty(filter.FilterText) ? 1 == 1 : (
                        x.Description.Contains(filter.FilterText) ||
                        x.No.Contains(filter.FilterText) ||
                        x.Code.Contains(filter.FilterText) ||
                        (x.User != null ? (x.User.FirstName + " " + x.User.LastName).Contains(filter.FilterText) : true) ||
                        (x.Company != null ? x.Company.Name.Contains(filter.FilterText) : true)))
                    &&
                    (filter.IsActive.HasValue ? x.IsActive == filter.IsActive : 1 == 1)
                    &&
                    (filter.IntId.HasValue ? x.Id == filter.IntId : 1 == 1)
                    &&
                    (string.IsNullOrEmpty(filter.No) ? 1 == 1 : (
                                x.No.Contains(filter.No)))

                                && (string.IsNullOrEmpty(filter.Code) ? 1 == 1 : (
                                x.Code.Contains(filter.Code)))

                                && (string.IsNullOrEmpty(filter.Description) ? 1 == 1 : (
                                x.Description.Contains(filter.Description)))

                                && (string.IsNullOrEmpty(filter.UserFullName) ? 1 == 1 : (
                                (x.User != null ? (x.User.FirstName + " " + x.User.LastName).Contains(filter.UserFullName) : false)))

                                && (string.IsNullOrEmpty(filter.UserCode) ? 1 == 1 : (
                                (x.User != null ? x.User.UserCode.Equals(filter.UserCode) : false)))

                                && (string.IsNullOrEmpty(filter.CompanyName) ? 1 == 1 : (
                                (x.Company != null ? x.Company.Name.Contains(filter.CompanyName) : false)))

                                );

                result.Data.TotalItem = customerCards.Count();

                if (filter.Take > 0)
                    customerCards = customerCards.OrderBy(x => x.CreatedDate).Skip(filter.Skip).Take(filter.Take);

                var data = ObjectMapper.Map<List<CustomerCard>, List<CustomerCardDto>>(await customerCards.ToListAsync());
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