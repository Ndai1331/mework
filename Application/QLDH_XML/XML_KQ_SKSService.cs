using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Contract;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;
using System;
using SqlServ4r.EntityFramework;
using Microsoft.Extensions.Configuration;

namespace Application.QLDH_XML
{
    public class XML_KQ_KSKService : ServiceBase, IXML_KQ_KSKService, ITransientDependency
    {
        private readonly XML_KQ_KSKRepository _xml_kq_kskRepository;
        private readonly IConfiguration _configuration;

        private readonly QLDHContext _context;
        private string myAppDbName = "DRCARE_DEV";
        private string qldhDbName = "QLDH_XML";
        public XML_KQ_KSKService(IConfiguration configuration, XML_KQ_KSKRepository xml_kq_kskRepository, QLDHContext context)
        {
            _xml_kq_kskRepository = xml_kq_kskRepository;
            _context = context;
            _configuration = configuration;
            myAppDbName = _configuration["ConnectionStrings:MyAppDbName"];
            qldhDbName = _configuration["ConnectionStrings:QLDHDbName"];
        }


        public async Task<XML_KQ_KSKDto> CreateAsync(CreateUpdateXML_KQ_KSKDto input)
        {
            var xml_kq_ksk = ObjectMapper.Map<CreateUpdateXML_KQ_KSKDto, XML_KQ_KSK>(input);
            await _xml_kq_kskRepository.AddAsync(xml_kq_ksk);

            return ObjectMapper.Map<XML_KQ_KSK, XML_KQ_KSKDto>(xml_kq_ksk);
        }


        public async Task<XML_KQ_KSKDto> UpdateAsync(CreateUpdateXML_KQ_KSKDto input, string malk)
        {
            var item = await _xml_kq_kskRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_kq_ksk = ObjectMapper.Map(input, item);
            await _xml_kq_kskRepository.UpdateAsync(xml_kq_ksk);
            return ObjectMapper.Map<XML_KQ_KSK, XML_KQ_KSKDto>(xml_kq_ksk);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_kq_ksk = await _xml_kq_kskRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_kq_ksk is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_kq_kskRepository.Remove(xml_kq_ksk);
        }

        public async Task<List<XML_KQ_KSKDto>> GetListAsync()
        {
            var xml_kq_ksks = await _xml_kq_kskRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_KQ_KSK>, List<XML_KQ_KSKDto>>(xml_kq_ksks);
        }


        public async Task<ApiResponseBase<List<XML_KQ_KSKDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_KQ_KSKDto>> result = new ApiResponseBase<List<XML_KQ_KSKDto>>();
            try
            {
                var query = _xml_kq_kskRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ? x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1
                );

                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_KQ_KSK> data = await query.ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_KQ_KSK>, List<XML_KQ_KSKDto>>(data);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
        public async Task<ApiResponseBase<List<XML_RESULT_EXAMINATION>>> GetViewListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_RESULT_EXAMINATION>> result = new ApiResponseBase<List<XML_RESULT_EXAMINATION>>();
            try
            {
                //string querySQL = "SELECT ksk.MA_BN, kq.MA_LK, kq.PHAN_LOAI_SK, ksk.NGAY_KHAM, "
                //    + " kq.CHIEU_CAO, "
                //    + " kq.CAN_NANG, "
                //    + " kq.BENH_TAT, "
                //    + " kq.CDHA_TDCN, "
                //    + " kq.XN_MAU, "
                //    + " kq.XN_NUOC_TIEU, "
                //    + " kq.XN_KHAC, "
                //    + " kq.MACH, "
                //    + " kq.HUYET_AP_TAM_TRUONG, "
                //    + " kq.HUYET_AP_TAM_THU, "
                //    + " kq.NHIET_DO, "
                //    + " kq.NHIP_THO "
                //    + " FROM XML_KSK ksk "
                //    + " LEFT JOIN XML_KQ_KSK kq ON ksk.MA_LK = kq.MA_LK" +
                //    $" WHERE MA_BN IN ({filter.FilterText}) ";


                string filterQuery = "";
                if (!string.IsNullOrEmpty(filter.PHANLOAISUCKHOE))
                {
                    filterQuery += $" AND kq.PHAN_LOAI_SK = '{filter.PHANLOAISUCKHOE}' ";
                }

                if (filter.GIOI_TINH.HasValue)
                {
                    filterQuery += $" AND ksk.GIOI_TINH = '{filter.GIOI_TINH}' ";
                }
                if (!string.IsNullOrEmpty(filter.BENH_TAT))
                {
                    filterQuery += $" AND kq.BENH_TAT LIKE N'%{filter.BENH_TAT}%' ";
                }

                if (!string.IsNullOrEmpty(filter.XN_NUOC_TIEU))
                {
                    filterQuery += $" AND kq.XN_NUOC_TIEU LIKE N'%{filter.XN_NUOC_TIEU}%' ";
                }
                if (!string.IsNullOrEmpty(filter.CDHA_TDCN))
                {
                    filterQuery += $" AND kq.CDHA_TDCN LIKE N'%{filter.CDHA_TDCN}%' ";
                }
                if (!string.IsNullOrEmpty(filter.XN_MAU))
                {
                    filterQuery += $" AND kq.XN_MAU LIKE N'%{filter.XN_MAU}%' ";
                }
                if (!string.IsNullOrEmpty(filter.MA_BN))
                {
                    filterQuery += $" AND ksk.MA_BN LIKE N'%{filter.MA_BN}%' ";
                }
                filterQuery += $" AND  CONVERT(DATETIME, ksk.NGAY_KHAM, 103) BETWEEN CONVERT(DATETIME, '{filter.FromDate.Value.ToString("dd/MM/yyyy")}', 103) AND " +
                        $" CONVERT(DATETIME, '{filter.ToDate.Value.ToString("dd/MM/yyyy")}', 103) ";


                string queryCount = "select ksk.MA_BN,  COUNT(*) OVER () AS Count " +
                    "FROM " + myAppDbName + ".[dbo].[Users] U " +
                    "LEFT JOIN " + qldhDbName + ".[dbo].[XML_KSK] ksk ON u.UserCode = ksk.MA_BN " +
                    $"LEFT JOIN XML_KQ_KSK kq ON ksk.MA_LK = kq.MA_LK WHERE  ksk.MA_BN IS NOT NULL AND u.CompanyId = {filter.CompanyId.Value}  {filterQuery} GROUP BY CompanyId, ksk.MA_BN" ;

                var dataCount = await _context.XML_COUNT_RESULT_EXAMINATION.FromSqlRaw(queryCount).ToListAsync();

                string queryMaBN = string.Join(",", dataCount.Skip(filter.Skip).Take(filter.Take).Select(x => string.Format("'{0}'", x.MA_BN)));

                string querySQL = "select U.CompanyId, ksk.MA_BN, ksk.HO_TEN, ksk.NGAY_SINH, ksk.GIOI_TINH, kq.MA_LK, kq.PHAN_LOAI_SK, ksk.NGAY_KHAM, kq.CHIEU_CAO, " +
                    " kq.CAN_NANG,  kq.BENH_TAT,  kq.CDHA_TDCN,  kq.XN_MAU,  kq.XN_NUOC_TIEU,  kq.XN_KHAC,  kq.MACH," +
                    " kq.HUYET_AP_TAM_TRUONG,  kq.HUYET_AP_TAM_THU,  kq.NHIET_DO,  kq.NHIP_THO " +
                    " from " + myAppDbName + ".[dbo].[Users] U " +
                    " LEFT JOIN " + qldhDbName + ".[dbo].[XML_KSK] ksk ON u.UserCode = ksk.MA_BN " +
                    " LEFT JOIN " + qldhDbName + ".[dbo].XML_KQ_KSK kq ON ksk.MA_LK = kq.MA_LK  " +
                    $" WHERE ksk.MA_BN IN ({(!string.IsNullOrEmpty(queryMaBN) ? queryMaBN : "9")}) {filterQuery}  ORDER BY CONVERT(DATETIME, ksk.NGAY_KHAM, 103) DESC ";

                var queryKSK = await _context.XML_RESULT_EXAMINATION.FromSqlRaw(querySQL).ToListAsync();
                result.Data = queryKSK;
                result.TotalItems = dataCount.Count == 0 ? 0 : dataCount.First().Count.Value;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

    }
}