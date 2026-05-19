using Contract;
using Contract.TheKhachHang;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Domain.TheKhacHang;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.BMIs;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.TheKhachHangs
{
    public class CustomerCardDepositService : ServiceBase, ICustomerCardDepositService, ITransientDependency
    {
        private readonly CustomerCardDepositRepository _customerCardDepositRepository;
        private readonly AttachFileRepository _attachFileRepository;
        private readonly CustomerCardRepository _customerCardRepository;

        public CustomerCardDepositService(CustomerCardDepositRepository customerCardDepositRepository, AttachFileRepository attachFileRepository, CustomerCardRepository customerCardRepository)
        {
            _customerCardDepositRepository = customerCardDepositRepository;
            _attachFileRepository = attachFileRepository;
            _customerCardRepository = customerCardRepository;
        }


        public async Task<ApiResponseBase<CustomerCardDepositDto>> CreateAsync(CreateUpdateCustomerCardDepositDto input)
        {
            ApiResponseBase<CustomerCardDepositDto> result = new ApiResponseBase<CustomerCardDepositDto>();
            try
            {
                var customerCardDeposit = ObjectMapper.Map<CreateUpdateCustomerCardDepositDto, CustomerCardDeposit>(input);



                await _customerCardDepositRepository.AddAsync(customerCardDeposit);

                var customerCard = await _customerCardRepository.FirstOrDefaultAsync(x => x.Id == input.CustomerCardId);
                if (customerCard != null)
                {
                    customerCard.Balance += input.DepositAmount;
                    await _customerCardRepository.UpdateAsync(customerCard);
                }

                result.Data = ObjectMapper.Map<CustomerCardDeposit, CustomerCardDepositDto>(customerCardDeposit);
                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                return result;
            }
        }


        public async Task<ApiResponseBase<CustomerCardDepositDto>> UpdateAsync(CreateUpdateCustomerCardDepositDto input, int id)
        {
            ApiResponseBase<CustomerCardDepositDto> result = new ApiResponseBase<CustomerCardDepositDto>();
            try
            {
                var item = await _customerCardDepositRepository.FirstOrDefaultAsync(x => x.Id == id);

                if (item is null)
                {
                    result.Message = HttpMessage.NotFound;
                    return result;
                }


                var customerCard = await _customerCardRepository.FirstOrDefaultAsync(x => x.Id == input.CustomerCardId);
                if (customerCard != null)
                {
                    customerCard.Balance -= item.DepositAmount;
                    customerCard.Balance += input.DepositAmount;
                    await _customerCardRepository.UpdateAsync(customerCard);
                }
                var customerCardDeposit = ObjectMapper.Map(input, item);
                await _customerCardDepositRepository.UpdateAsync(customerCardDeposit);
                result.Data = ObjectMapper.Map<CustomerCardDeposit, CustomerCardDepositDto>(customerCardDeposit);
                return result;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                return result;
            }
        }

        public async Task DeleteAsync(int id)
        {
            var customerCardDeposit = await _customerCardDepositRepository.FirstOrDefaultAsync(x => x.Id == id);

            if (customerCardDeposit is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            var attachFiles = await _attachFileRepository.GetListAsync(x => x.CardDepositId == id && x.AttachFileType == TheKHAttachFileType.Deposit);
            if (attachFiles != null && attachFiles.Count > 0)
            {
                _attachFileRepository.RemoveRange(attachFiles);
            }

            var customerCard = await _customerCardRepository.FirstOrDefaultAsync(x => x.Id == customerCardDeposit.CustomerCardId);
            if (customerCard != null)
            {
                customerCard.Balance -= customerCardDeposit.DepositAmount;
                await _customerCardRepository.UpdateAsync(customerCard);
            }

            _customerCardDepositRepository.Remove(customerCardDeposit);
        }
        public async Task<ApiResponseBase<SearchResponseDto<CustomerCardDepositDto>>> GetListAsync(BaseFilterPagingDto filter)
        {
            ApiResponseBase<SearchResponseDto<CustomerCardDepositDto>> result = new ApiResponseBase<SearchResponseDto<CustomerCardDepositDto>>();

            try
            {
                result.Data = new SearchResponseDto<CustomerCardDepositDto>();

                var customerCardDeposits = _customerCardDepositRepository
                    .GetQueryable()
                    .Include(x => x.AttachFiles)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.CardType)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.User)
                    .Include(x => x.CustomerCard)
                    .ThenInclude(x => x.Company)
                    .AsQueryable()
                    .Where(x =>
                        (string.IsNullOrEmpty(filter.FilterText) ? 1 == 1 : (
                        x.InvoiceNo.Contains(filter.FilterText) ||
                        x.Description.Contains(filter.FilterText)))
                    &&
                    (filter.IntId.HasValue ? x.Id == filter.IntId : 1 == 1)
                &&
                (string.IsNullOrEmpty(filter.InvoiceNo) ? 1 == 1 : (
                            x.InvoiceNo.Contains(filter.InvoiceNo)))

                && (string.IsNullOrEmpty(filter.CustomerCardNo) ? 1 == 1 : (
                    x.CustomerCard != null ? x.CustomerCard.No.Contains(filter.CustomerCardNo) : false))

                && (string.IsNullOrEmpty(filter.Description) ? 1 == 1 : (
                            x.Description.Contains(filter.Description)))

                && (string.IsNullOrEmpty(filter.DepositName) ? 1 == 1 : (
                            x.DepositName.Contains(filter.DepositName)))

                && (string.IsNullOrEmpty(filter.CashierName) ? 1 == 1 : (
                            x.CashierName.Contains(filter.CashierName)))
                && (string.IsNullOrEmpty(filter.UserCode) ? 1 == 1 : (
                            x.CustomerCard != null ? x.CustomerCard.User != null ? x.CustomerCard.User.UserCode.Equals(filter.UserCode) : false : false))

                && (string.IsNullOrEmpty(filter.UserFullName) ? 1 == 1 : (
                            (x.CustomerCard != null ? (x.CustomerCard.User != null ? (x.CustomerCard.User.FirstName + " " + x.CustomerCard.User.LastName).Contains(filter.UserFullName) : false) : false)))
                );



                result.Data.TotalItem = customerCardDeposits.Count();

                if (filter.Take > 0)
                    customerCardDeposits = customerCardDeposits.OrderBy(x => x.CreatedDate).Skip(filter.Skip).Take(filter.Take);

                var data = ObjectMapper.Map<List<CustomerCardDeposit>, List<CustomerCardDepositDto>>(await customerCardDeposits.ToListAsync());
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