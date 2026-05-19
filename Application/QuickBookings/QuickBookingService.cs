using Application.Helpers;
using Contract;
using Contract.QuickBookings;
using Core.Const;
using Core.Exceptions;
using Domain.QuickBookings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using SqlServ4r.Repository.QuickBookings;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QuickBookings
{
    public class QuickBookingService :ServiceBase,IQuickBookingService,ITransientDependency
    {
        private readonly QuickBookingRepository _repository;
        private readonly IConfiguration _configuration;
        
        public QuickBookingService(QuickBookingRepository repository
                ,IConfiguration configuration
           )
        {
            _repository = repository;
            _configuration = configuration;
        }


        public async Task<QuickBookingDto> CreateAsync(QuickBookingDto input)
        {   
            var item = ObjectMapper.Map<QuickBookingDto, QuickBooking>(input);
            item.CreatedUserId = input.CreatedUserId;
            await _repository.AddAsync(item);
            
            return ObjectMapper.Map<QuickBooking,QuickBookingDto>(item);
        }



        public async Task<QuickBookingDto> UpdateAsync(QuickBookingDto input, Guid id)
        {
            var item = await _repository.FirstOrDefaultAsync(x => x.Id == id);
            if(input.UserId == Guid.Empty){
                input.UserId = null;
            }
            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            item.ModifiedUserId = input.ModifiedUserId;
            item.UserDate = input.UserDate;
            var appConfig = ObjectMapper.Map(input,item);
            await _repository.UpdateAsync(appConfig);
            return ObjectMapper.Map<QuickBooking,QuickBookingDto>(appConfig);
        }

 

        public async Task DeleteAsync(Guid id)
        {
            var item = await _repository.FirstOrDefaultAsync(x => x.Id == id);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            
            _repository.Remove(item);
        }

        public async Task<List<QuickBookingDto>> GetListAsync(BaseFilterByDateTimeDto input)
        {
            try{
                var bookings = await _repository.GetQueryable()
                                .Include(x => x.Doctor)
                                .Include(x => x.User)
                                .Include(x => x.UserDateNavigation)
                                .Include(x=>x.Service)
                                .AsSplitQuery()
                                .WhereIf(input != null && input.FromDate != null, x => x.RegisterTime >= input.FromDate)
                                .WhereIf(input != null && input.ToDate != null, x => x.RegisterTime <= input.ToDate)
                                .OrderByDescending(x => x.RegisterTime)
                                .ToListAsync();
                            return ObjectMapper.Map<List<QuickBooking>,List<QuickBookingDto>>(bookings);
            }catch(Exception ex){
                Console.Write(ex.Message);
                return null;
            }
            
        }

        public async Task<QuickBookingDto> GetByIdAsync(Guid id)
        {
            var booking = await _repository.GetQueryable()
                                .Include(x => x.Doctor)
                                .Include(x => x.User)
                                .Include(x => x.UserDateNavigation)
                                .Include(x=>x.Service).FirstOrDefaultAsync(x => x.Id == id);
            return ObjectMapper.Map<QuickBooking,QuickBookingDto>(booking);
        }
        


        public async Task<ApiResponseBase<byte[]>> ExportExcel(BaseFilterByDateTimeDto filters)
        {
            ApiResponseBase<byte[]> result = new ApiResponseBase<byte[]>();
            try
            {
                filters.Skip = 0;
                filters.Take = int.MaxValue;
                var datas = await GetListAsync(filters);
               
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using ExcelPackage pack = new ExcelPackage();
                ExcelWorksheet ws = pack.Workbook.Worksheets.Add(
                    DateTime.Now.ToString("yyyy-MM-dd")
                );
                var res = datas.Select(x => new {
                    x.FullName,
                    x.Phone,
                    x.IdentityNumberOrPassport,
                    x.YearOfBirth,
                    x.Gender,
                    x.Address, 
                    x.ServiceName,
                    RegisterTime = x.RegisterTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    x.Status,
                    x.UserName,
                    x.DoctorFullName,
                    x.Campaign,
                    x.Click,
                    x.IpAddress,
                    x.LogInfomation
                });
                ws.Cells["A1"].LoadFromCollection(res, true, TableStyles.Light1);
                result.Data = pack.GetAsByteArray();
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

    }
}