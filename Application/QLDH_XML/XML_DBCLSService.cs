using Contract.QLDH_XML.XML_CHECKINs;
using Contract;
using Contract.QLDH_XML.XML_DBCLSs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_DBCLSService : ServiceBase, IXML_DBCLSService, ITransientDependency
    {
        private readonly XML_DBCLSRepository _xml_dbclsRepository;


        public XML_DBCLSService(XML_DBCLSRepository xml_dbclsRepository)
        {
            _xml_dbclsRepository = xml_dbclsRepository;
        }


        public async Task<XML_DBCLSDto> CreateAsync(CreateUpdateXML_DBCLSDto input)
        {
            var xml_dbcls = ObjectMapper.Map<CreateUpdateXML_DBCLSDto, XML_DBCLS>(input);
            await _xml_dbclsRepository.AddAsync(xml_dbcls);

            return ObjectMapper.Map<XML_DBCLS, XML_DBCLSDto>(xml_dbcls);
        }


        public async Task<XML_DBCLSDto> UpdateAsync(CreateUpdateXML_DBCLSDto input, string malk)
        {
            var item = await _xml_dbclsRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_dbcls = ObjectMapper.Map(input, item);
            await _xml_dbclsRepository.UpdateAsync(xml_dbcls);
            return ObjectMapper.Map<XML_DBCLS, XML_DBCLSDto>(xml_dbcls);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_dbcls = await _xml_dbclsRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_dbcls is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_dbclsRepository.Remove(xml_dbcls);
        }

        public async Task<List<XML_DBCLSDto>> GetListAsync()
        {
            var xml_dbclss = await _xml_dbclsRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_DBCLS>, List<XML_DBCLSDto>>(xml_dbclss);
        }

        public async Task<ApiResponseBase<List<XML_DBCLSDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_DBCLSDto>> result = new ApiResponseBase<List<XML_DBCLSDto>>();
            try
            {
                var query = _xml_dbclsRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ? x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1
                );

                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_DBCLS> data = await query.ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_DBCLS>, List<XML_DBCLSDto>>(data);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}