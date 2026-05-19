using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using Contract;
using Contract.QLDH_XML.XML_DVCLSs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_DVCLSService : ServiceBase, IXML_DVCLSService, ITransientDependency
    {
        private readonly XML_DVCLSRepository _xml_dvclssRepository;


        public XML_DVCLSService(XML_DVCLSRepository xml_dvclssRepository)
        {
            _xml_dvclssRepository = xml_dvclssRepository;
        }


        public async Task<XML_DVCLSDto> CreateAsync(CreateUpdateXML_DVCLSDto input)
        {
            var xml_dvclss = ObjectMapper.Map<CreateUpdateXML_DVCLSDto, XML_DVCLS>(input);
            await _xml_dvclssRepository.AddAsync(xml_dvclss);

            return ObjectMapper.Map<XML_DVCLS, XML_DVCLSDto>(xml_dvclss);
        }


        public async Task<XML_DVCLSDto> UpdateAsync(CreateUpdateXML_DVCLSDto input, string malk)
        {
            var item = await _xml_dvclssRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_dvclss = ObjectMapper.Map(input, item);
            await _xml_dvclssRepository.UpdateAsync(xml_dvclss);
            return ObjectMapper.Map<XML_DVCLS, XML_DVCLSDto>(xml_dvclss);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_dvclss = await _xml_dvclssRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_dvclss is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_dvclssRepository.Remove(xml_dvclss);
        }

        public async Task<List<XML_DVCLSDto>> GetListAsync()
        {
            var xml_dvclsss = await _xml_dvclssRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_DVCLS>, List<XML_DVCLSDto>>(xml_dvclsss);
        }
        public async Task<ApiResponseBase<List<XML_DVCLSDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_DVCLSDto>> result = new ApiResponseBase<List<XML_DVCLSDto>>();
            try
            {
                var query = _xml_dvclssRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ? x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1
                );

                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_DVCLS> data = await query.ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_DVCLS>, List<XML_DVCLSDto>>(data);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}