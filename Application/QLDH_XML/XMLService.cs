using Contract;
using Contract.QLDH_XML.XMLs;
using Contract.QLHD_XML.XMLs;
using Contract.Statistics;
using Contract.UnitStatistics;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Globalization;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XMLService : ServiceBase, IXMLService, ITransientDependency
    {
        private readonly QLDHContext _context;

        public XMLService(
            QLDHContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseBase<XMLDashboardDto>> GetDashboardService(StatisticFilter filter)
        {
            ApiResponseBase<XMLDashboardDto> result = new ApiResponseBase<XMLDashboardDto>();
            try
            {
                string query = $"SELECT GIOI_TINH FROM XML_CHECKIN WHERE convert(datetime, NGAY_VAO, 103)" +
                    $" between convert(datetime,'{filter.StartDay.Value.ToString("dd/MM/yyyy")}',103) AND " +
                    $" convert(datetime,'{filter.EndDay.Value.ToString("dd/MM/yyyy")}',103) ";

                var queryCheckIn = await _context.XML_CHECKIN.FromSqlRaw(query)
                    .GroupBy(q => q.GIOI_TINH)
                    .OrderByDescending(gp => gp.Count())
                    .Take(10).Select(g => new DataItem { Label = g.Key == 1 ? "NAM" : "NỮ", Value = g.Count() }).ToArrayAsync();


                query = $"SELECT MA_BENH_CHINH FROM XML_TONGHOP WHERE convert(datetime, NGAY_VAO, 103)" +
                    $" between convert(datetime,'{filter.StartDay.Value.ToString("dd/MM/yyyy")}',103) AND " +
                    $" convert(datetime,'{filter.EndDay.Value.ToString("dd/MM/yyyy")}',103) ";

                var queryTongHop = await _context.XML_TONGHOP.FromSqlRaw(query)
                   .GroupBy(q => q.MA_BENH_CHINH)
                   .OrderByDescending(gp => gp.Count())
                   .Take(10).Select(g => new DataItem { Label = g.Key, Value = g.Count() }).ToArrayAsync();


                query = $"SELECT PHAN_LOAI_SK FROM XML_KQ_KSK WHERE convert(datetime, NGAY_KET_LUAN, 103)" +
                  $" between convert(datetime,'{filter.StartDay.Value.ToString("dd/MM/yyyy")}',103) AND " +
                  $" convert(datetime,'{filter.EndDay.Value.ToString("dd/MM/yyyy")}',103) ";

                var queryKQKSK = await _context.XML_KQ_KSK.FromSqlRaw(query)
                  .GroupBy(q => q.PHAN_LOAI_SK)
                  .OrderByDescending(gp => gp.Count())
                  .Take(10).Select(g => new DataItem { Label = g.Key, Value = g.Count() }).ToArrayAsync();


                result.Data = new XMLDashboardDto
                {
                    GenderChart = queryCheckIn,
                    TypeHealthChart = queryKQKSK,
                    ICD10Chart = queryTongHop
                };
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }

    }
}