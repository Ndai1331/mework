using Contract;
using Contract.QLDH_XML.XML_BNNs;
using Contract.QLDH_XML.XML_CHECKINs;
using Core.Const;
using Core.Exceptions;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.QLDH_XMLs;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.QLDH_XML
{
    public class XML_BNNService : ServiceBase, IXML_BNNService, ITransientDependency
    {
        private readonly XML_BNNRepository _xml_bnnRepository;


        public XML_BNNService(XML_BNNRepository xml_bnnRepository)
        {
            _xml_bnnRepository = xml_bnnRepository;
        }


        public async Task<XML_BNNDto> CreateAsync(CreateUpdateXML_BNNDto input)
        {
            var xml_bnn = ObjectMapper.Map<CreateUpdateXML_BNNDto, XML_BNN>(input);
            await _xml_bnnRepository.AddAsync(xml_bnn);

            return ObjectMapper.Map<XML_BNN, XML_BNNDto>(xml_bnn);
        }


        public async Task<XML_BNNDto> UpdateAsync(CreateUpdateXML_BNNDto input, string malk)
        {
            var item = await _xml_bnnRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (item is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }

            var xml_bnn = ObjectMapper.Map(input, item);
            await _xml_bnnRepository.UpdateAsync(xml_bnn);
            return ObjectMapper.Map<XML_BNN, XML_BNNDto>(xml_bnn);
        }

        public async Task DeleteAsync(string malk)
        {
            var xml_bnn = await _xml_bnnRepository.FirstOrDefaultAsync(x => x.MA_LK == malk);

            if (xml_bnn is null)
            {
                throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
            }
            _xml_bnnRepository.Remove(xml_bnn);
        }

        public async Task<List<XML_BNNDto>> GetListAsync()
        {
            var xml_bnns = await _xml_bnnRepository.GetQueryable().
                OrderBy(x => x.STT).ToListAsync();
            return ObjectMapper.Map<List<XML_BNN>, List<XML_BNNDto>>(xml_bnns);
        }

        public async Task<ApiResponseBase<List<XML_BNNDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            ApiResponseBase<List<XML_BNNDto>> result = new ApiResponseBase<List<XML_BNNDto>>();
            try
            {
                var query = _xml_bnnRepository
                    .GetQueryable()
                    .AsNoTracking()
                    .Where(x =>
                    !filter.MA_LK.IsNullOrEmpty() ? x.MA_LK.Trim().ToLower().Equals(filter.MA_LK.Trim().ToLower()) : 1 == 1
                );

                if (filter.Take > 0)
                    query = query.OrderBy(x => x.STT).Skip(filter.Skip).Take(filter.Take);
                else
                    query = query.OrderBy(x => x.STT);

                List<XML_BNN> xml_checkins = await query.ToListAsync();


                result.Data = ObjectMapper.Map<List<XML_BNN>, List<XML_BNNDto>>(xml_checkins);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }

            return result;
        }
    }
}