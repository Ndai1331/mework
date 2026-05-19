using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_TONGHOPs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_TONGHOPService : ServiceBase, IXML_TONGHOPService, ITransientDependency
    {
        private readonly XML_TONGHOPRepository _xml_tonghopRepository;


        public XML_TONGHOPService(XML_TONGHOPRepository xml_tonghopRepository)
        {
            _xml_tonghopRepository = xml_tonghopRepository;
        }


        public async Task<XML_TONGHOPDto> CreateAsync(CreateUpdateXML_TONGHOPDto input)
        {
            var xml_tonghop = ObjectMapper.Map<CreateUpdateXML_TONGHOPDto, XML_TONGHOP>(input);
            await _xml_tonghopRepository.AddAsync(xml_tonghop);

            return ObjectMapper.Map<XML_TONGHOP, XML_TONGHOPDto>(xml_tonghop);
        }


        public async Task<XML_TONGHOPDto> UpdateAsync(CreateUpdateXML_TONGHOPDto input, string malk)
        {
            var item = await _xml_tonghopRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_tonghop = ObjectMapper.Map(input, item);
            await _xml_tonghopRepository.UpdateAsync(xml_tonghop);
            return ObjectMapper.Map<XML_TONGHOP, XML_TONGHOPDto>(xml_tonghop);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_tonghop = await _xml_tonghopRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_tonghop is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_tonghopRepository.Remove(xml_tonghop);
        }

        public async Task<ApiResponseBase<List<XML_TONGHOPDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_TONGHOPDto>> result = new ApiResponseBase<List<XML_TONGHOPDto>>();
            try
            {
                var query = _xml_tonghopRepository
                .GetQueryable()
                .AsNoTracking()
                .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ?  x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1 &&
                    !filter.MA_BN.IsNullOrEmpty() ?  x.MA_BN.Trim().ToLower().Equals(filter.MA_BN.Trim().ToLower()) : 1 == 1
                );

                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_TONGHOP> xml_tonghops = await query.ToListAsync();
                result.Data = ObjectMapper.Map<List<XML_TONGHOP>, List<XML_TONGHOPDto>>(xml_tonghops);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;

        }
    }
}