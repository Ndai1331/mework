using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_KSKs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_KSKService : ServiceBase, IXML_KSKService, ITransientDependency
    {
        private readonly XML_KSKRepository _xml_kskRepository;


        public XML_KSKService(XML_KSKRepository xml_kskRepository)
        {
            _xml_kskRepository = xml_kskRepository;
        }


        public async Task<XML_KSKDto> CreateAsync(CreateUpdateXML_KSKDto input)
        {
            var xml_ksk = ObjectMapper.Map<CreateUpdateXML_KSKDto, XML_KSK>(input);
            await _xml_kskRepository.AddAsync(xml_ksk);

            return ObjectMapper.Map<XML_KSK, XML_KSKDto>(xml_ksk);
        }


        public async Task<XML_KSKDto> UpdateAsync(CreateUpdateXML_KSKDto input, string malk)
        {
            var item = await _xml_kskRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_ksk = ObjectMapper.Map(input, item);
            await _xml_kskRepository.UpdateAsync(xml_ksk);
            return ObjectMapper.Map<XML_KSK, XML_KSKDto>(xml_ksk);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_ksk = await _xml_kskRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_ksk is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_kskRepository.Remove(xml_ksk);
        }

        public async Task<List<XML_KSKDto>> GetListAsync()
        {
            var xml_ksks = await _xml_kskRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_KSK>, List<XML_KSKDto>>(xml_ksks);
        }

        public async Task<List<XML_KSKDto>> GetListAsync(XML_KSKFilterPagingDto filter)
        {
            var query = _xml_kskRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.MA_LK.Contains(filter.FilterText));

            if (filter.Take > 0)
                query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
            else
                query = query.OrderBy(x => x.STT);

            List<XML_KSK> xml_ksks = await query.ToListAsync();
            return ObjectMapper.Map<List<XML_KSK>, List<XML_KSKDto>>(xml_ksks);
        }
        public async Task<ApiResponseBase<List<XML_KSKDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_KSKDto>> result = new ApiResponseBase<List<XML_KSKDto>>();
            try
            {
                var query = _xml_kskRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ? x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1
                );

                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_KSK> data = await query.ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_KSK>, List<XML_KSKDto>>(data);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}