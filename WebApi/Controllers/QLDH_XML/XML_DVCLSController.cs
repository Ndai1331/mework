using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DVCLSs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_DVCLS/")]
    [AllowAnonymous]

    public class XML_DVCLSController
    {
        private XML_DVCLSService _xml_dvclsService;
        public XML_DVCLSController(XML_DVCLSService xml_dvclsService)
        {
            _xml_dvclsService = xml_dvclsService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_DVCLSDto> CreateAsync(CreateUpdateXML_DVCLSDto input)
        {
            return await _xml_dvclsService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_DVCLSDto> UpdateAsync(CreateUpdateXML_DVCLSDto input, string malk)
        {
            return  await _xml_dvclsService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_dvclsService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_DVCLSDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_dvclsService.GetListAsync(filter);
        }
	}
}