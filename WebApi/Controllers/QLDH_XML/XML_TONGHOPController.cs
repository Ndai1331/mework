using Application.QLDH_XML;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract;
using Contract.QLDH_XML.XML_TONGHOPs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_TONGHOP/")]
    [AllowAnonymous]

    public class XML_TONGHOPController
    {
        private XML_TONGHOPService _xml_tonghopService;
        public XML_TONGHOPController(XML_TONGHOPService xml_tonghopService)
        {
            _xml_tonghopService = xml_tonghopService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_TONGHOPDto> CreateAsync(CreateUpdateXML_TONGHOPDto input)
        {
            return await _xml_tonghopService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_TONGHOPDto> UpdateAsync(CreateUpdateXML_TONGHOPDto input, string malk)
        {
            return  await _xml_tonghopService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_tonghopService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_TONGHOPDto>>> GetListAsync(XMLFilterPagingDto filter)
        {
            return await _xml_tonghopService.GetListAsync(filter);
        }
    }
}