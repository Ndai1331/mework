using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_THUOCs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_THUOCService : ServiceBase, IXML_THUOCService, ITransientDependency
    {
        private readonly XML_THUOCRepository _xml_thuocRepository;


        public XML_THUOCService(XML_THUOCRepository xml_thuocRepository)
        {
            _xml_thuocRepository = xml_thuocRepository;
        }


        public async Task<XML_THUOCDto> CreateAsync(CreateUpdateXML_THUOCDto input)
        {
            var xml_thuoc = ObjectMapper.Map<CreateUpdateXML_THUOCDto, XML_THUOC>(input);
            await _xml_thuocRepository.AddAsync(xml_thuoc);

            return ObjectMapper.Map<XML_THUOC, XML_THUOCDto>(xml_thuoc);
        }


        public async Task<XML_THUOCDto> UpdateAsync(CreateUpdateXML_THUOCDto input, string malk)
        {
            var item = await _xml_thuocRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_thuoc = ObjectMapper.Map(input, item);
            await _xml_thuocRepository.UpdateAsync(xml_thuoc);
            return ObjectMapper.Map<XML_THUOC, XML_THUOCDto>(xml_thuoc);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_thuoc = await _xml_thuocRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_thuoc is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_thuocRepository.Remove(xml_thuoc);
        }

        public async Task<List<XML_THUOCDto>> GetListAsync()
        {
            var xml_thuocs = await _xml_thuocRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_THUOC>, List<XML_THUOCDto>>(xml_thuocs);
        }

        public async Task<List<XML_THUOCDto>> GetListAsync(XML_THUOCFilterPagingDto filter)
        {
            var query = _xml_thuocRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x => x.MA_LK.Contains(filter.FilterText));

            if (filter.Take > 0)
                query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
            else
                query = query.OrderBy(x => x.STT);

            List<XML_THUOC> xml_thuocs = await query.ToListAsync();
            return ObjectMapper.Map<List<XML_THUOC>, List<XML_THUOCDto>>(xml_thuocs);
        }


        public async Task<ApiResponseBase<List<XML_THUOCDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_THUOCDto>> result = new ApiResponseBase<List<XML_THUOCDto>>();
            try
            {
                var query = _xml_thuocRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ? x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1
                );


                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_THUOC> data = await query.ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_THUOC>, List<XML_THUOCDto>>(data);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}