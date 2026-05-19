using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_KQ_KSKs;
using Domain.QLDH_Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_KQ_KSK/")]
    [AllowAnonymous]

    public class XML_KQ_KSKController
    {
        private XML_KQ_KSKService _xml_kq_kskService;
        public XML_KQ_KSKController(XML_KQ_KSKService xml_kq_kskService)
        {
            _xml_kq_kskService = xml_kq_kskService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_KQ_KSKDto> CreateAsync(CreateUpdateXML_KQ_KSKDto input)
        {
            return await _xml_kq_kskService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_KQ_KSKDto> UpdateAsync(CreateUpdateXML_KQ_KSKDto input, string malk)
        {
            return  await _xml_kq_kskService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_kq_kskService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_KQ_KSKDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_kq_kskService.GetListAsync(filter);
        }

        [HttpPost]
        [Route("get-view-list")]
        public async Task<ApiResponseBase<List<XML_RESULT_EXAMINATION>>> GetViewListAsync(XMLFilterPagingDto filter)
        {
            return await _xml_kq_kskService.GetViewListAsync(filter);
        }

    }
}