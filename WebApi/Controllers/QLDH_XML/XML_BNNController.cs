using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_BNNs;
using Contract.QLDH_XML.XML_CHECKINs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_BNN/")]
    [AllowAnonymous]

    public class XML_BNNController
    {
        private XML_BNNService _xml_bnnService;
        public XML_BNNController(XML_BNNService xml_bnnService)
        {
            _xml_bnnService = xml_bnnService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_BNNDto> CreateAsync(CreateUpdateXML_BNNDto input)
        {
            return await _xml_bnnService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_BNNDto> UpdateAsync(CreateUpdateXML_BNNDto input, string malk)
        {
            return  await _xml_bnnService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_bnnService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_BNNDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_bnnService.GetListAsync(filter);
        }
	}
}