using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVKTVTYTs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_DVKTVTYT/")]
    [AllowAnonymous]

    public class XML_DVKTVTYTController
    {
        private XML_DVKTVTYTService _xml_dvktvtytService;
        public XML_DVKTVTYTController(XML_DVKTVTYTService xml_dvktvtytService)
        {
            _xml_dvktvtytService = xml_dvktvtytService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_DVKTVTYTDto> CreateAsync(CreateUpdateXML_DVKTVTYTDto input)
        {
            return await _xml_dvktvtytService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_DVKTVTYTDto> UpdateAsync(CreateUpdateXML_DVKTVTYTDto input, string malk)
        {
            return  await _xml_dvktvtytService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_dvktvtytService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_DVKTVTYTDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_dvktvtytService.GetListAsync(filter);
        }
	}
}