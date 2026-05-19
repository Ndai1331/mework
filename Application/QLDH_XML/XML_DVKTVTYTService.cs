using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVKTVTYTs;
using Contract;
using Contract.QLDH_XML.XML_DVKTVTYTs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_DVKTVTYTService : ServiceBase, IXML_DVKTVTYTService, ITransientDependency
    {
        private readonly XML_DVKTVTYTRepository _xml_dvktvtytsRepository;


        public XML_DVKTVTYTService(XML_DVKTVTYTRepository xml_dvktvtytsRepository)
        {
            _xml_dvktvtytsRepository = xml_dvktvtytsRepository;
        }


        public async Task<XML_DVKTVTYTDto> CreateAsync(CreateUpdateXML_DVKTVTYTDto input)
        {
            var xml_dvktvtyts = ObjectMapper.Map<CreateUpdateXML_DVKTVTYTDto, XML_DVKTVTYT>(input);
            await _xml_dvktvtytsRepository.AddAsync(xml_dvktvtyts);

            return ObjectMapper.Map<XML_DVKTVTYT, XML_DVKTVTYTDto>(xml_dvktvtyts);
        }


        public async Task<XML_DVKTVTYTDto> UpdateAsync(CreateUpdateXML_DVKTVTYTDto input, string malk)
        {
            var item = await _xml_dvktvtytsRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_dvktvtyts = ObjectMapper.Map(input, item);
            await _xml_dvktvtytsRepository.UpdateAsync(xml_dvktvtyts);
            return ObjectMapper.Map<XML_DVKTVTYT, XML_DVKTVTYTDto>(xml_dvktvtyts);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_dvktvtyts = await _xml_dvktvtytsRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_dvktvtyts is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_dvktvtytsRepository.Remove(xml_dvktvtyts);
        }

        public async Task<List<XML_DVKTVTYTDto>> GetListAsync()
        {
            var xml_dvktvtytss = await _xml_dvktvtytsRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_DVKTVTYT>, List<XML_DVKTVTYTDto>>(xml_dvktvtytss);
        }

        public async Task<ApiResponseBase<List<XML_DVKTVTYTDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_DVKTVTYTDto>> result = new ApiResponseBase<List<XML_DVKTVTYTDto>>();
            try
            {
                var query = _xml_dvktvtytsRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ? x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1
                );

                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_DVKTVTYT> data = await query.ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_DVKTVTYT>, List<XML_DVKTVTYTDto>>(data);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}