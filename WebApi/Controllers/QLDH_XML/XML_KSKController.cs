using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_KSKs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_KSK/")]
    [AllowAnonymous]

    public class XML_KSKController
    {
        private XML_KSKService _xml_kskService;
        public XML_KSKController(XML_KSKService xml_kskService)
        {
            _xml_kskService = xml_kskService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_KSKDto> CreateAsync(CreateUpdateXML_KSKDto input)
        {
            return await _xml_kskService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_KSKDto> UpdateAsync(CreateUpdateXML_KSKDto input, string malk)
        {
            return  await _xml_kskService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_kskService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_KSKDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_kskService.GetListAsync(filter);
        }
	}
}