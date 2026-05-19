using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.UnitStatistics;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.Repository.QLDH_XMLs;
using System;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_CHECKINService : ServiceBase, IXML_CHECKINService, ITransientDependency
    {
        private readonly XML_CHECKINRepository _xml_checkinRepository;
        private readonly QLDHContext _context;
        private readonly DreamContext _dreamContext;

        public XML_CHECKINService(XML_CHECKINRepository xml_checkinRepository, QLDHContext context, DreamContext  dreamContext)
        {
            _xml_checkinRepository = xml_checkinRepository;
            _context = context;
            _dreamContext = dreamContext;
        }


        public async Task<XML_CHECKINDto> CreateAsync(CreateUpdateXML_CHECKINDto input)
        {
            var xml_checkin = ObjectMapper.Map<CreateUpdateXML_CHECKINDto, XML_CHECKIN>(input);
            await _xml_checkinRepository.AddAsync(xml_checkin);

            return ObjectMapper.Map<XML_CHECKIN, XML_CHECKINDto>(xml_checkin);
        }


        public async Task<XML_CHECKINDto> UpdateAsync(CreateUpdateXML_CHECKINDto input, string malk)
        {
            var item = await _xml_checkinRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_checkin = ObjectMapper.Map(input, item);
            await _xml_checkinRepository.UpdateAsync(xml_checkin);
            return ObjectMapper.Map<XML_CHECKIN, XML_CHECKINDto>(xml_checkin);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_checkin = await _xml_checkinRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_checkin is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_checkinRepository.Remove(xml_checkin);
        }

        public async Task<List<XML_CHECKINDto>> GetListAsync()
        {
            var xml_checkins = await _xml_checkinRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_CHECKIN>, List<XML_CHECKINDto>>(xml_checkins);
        }

        public async Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_CHECKINDto>> result = new ApiResponseBase<List<XML_CHECKINDto>>();
            try
            {

                var mabn = filter.MA_BN.Split('_')[0];

                string querySQL = "SELECT * FROM XML_CHECKIN " + ((!string.IsNullOrEmpty(mabn) || !string.IsNullOrEmpty(filter.MA_LK)) ? " WHERE " : "");

                if (!string.IsNullOrEmpty(mabn))
                {
                    querySQL += $" MA_BN LIKE N'%{mabn}%'";
                }
                if (!string.IsNullOrEmpty(filter.MA_LK))
                {
                    querySQL += $" MA_LK LIKE N'%{filter.MA_LK}%'";
                }

                querySQL += $" ORDER BY convert(datetime,NGAY_VAO,103) desc OFFSET {filter.Skip} ROWS FETCH NEXT {filter.Take} ROWS ONLY";


                var queryCheckIn = await _context.XML_CHECKIN.FromSqlRaw(querySQL).ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_CHECKIN>, List<XML_CHECKINDto>>(queryCheckIn);

            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }

        public async Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListByDeviceIdAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_CHECKINDto>> result = new ApiResponseBase<List<XML_CHECKINDto>>();
            try
            {
                var deviceId = filter.MA_BN.Split('_')[1];
                var mabn = filter.MA_BN.Split('_')[0];
                if (!string.IsNullOrEmpty(deviceId))
                {
                    var userToken = _dreamContext.UserTokens.FirstOrDefault(x => x.LoginProvider == "Website" && x.Name == deviceId);
                    if (userToken != null)
                    {
                        string querySQL = "SELECT * ," +
                            " (SELECT COUNT(*) FROM  XML_THUOC WHERE MA_LK = ck.MA_LK) AS CountThuoc," +
                            " (SELECT COUNT(*) FROM  XML_DVCLS WHERE MA_LK = ck.MA_LK) AS CountDVCLS" +
                            " FROM XML_CHECKIN ck " + ((!string.IsNullOrEmpty(mabn) || !string.IsNullOrEmpty(filter.MA_LK)) ? " WHERE " : "");

                        if (!string.IsNullOrEmpty(mabn))
                        {
                            querySQL += $" MA_BN LIKE N'%{mabn}%'";
                        }
                        if (!string.IsNullOrEmpty(filter.MA_LK))
                        {
                            querySQL += $" MA_LK LIKE N'%{filter.MA_LK}%'";
                        }

                        querySQL += $" ORDER BY convert(datetime,NGAY_VAO,103) desc OFFSET {filter.Skip} ROWS FETCH NEXT {filter.Take} ROWS ONLY";


                        var queryCheckIn = await _context.XML_CHECKIN.FromSqlRaw(querySQL).ToListAsync();


                        result.Data = ObjectMapper.Map<List<XML_CHECKIN>, List<XML_CHECKINDto>>(queryCheckIn);
                    }
                }

            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}