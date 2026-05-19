using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_THUOCs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_THUOC/")]
    [AllowAnonymous]

    public class XML_THUOCController
    {
        private XML_THUOCService _xml_thuocService;
        public XML_THUOCController(XML_THUOCService xml_thuocService)
        {
            _xml_thuocService = xml_thuocService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_THUOCDto> CreateAsync(CreateUpdateXML_THUOCDto input)
        {
            return await _xml_thuocService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_THUOCDto> UpdateAsync(CreateUpdateXML_THUOCDto input, string malk)
        {
            return  await _xml_thuocService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_thuocService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_THUOCDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_thuocService.GetListAsync(filter);
        }
	}
}