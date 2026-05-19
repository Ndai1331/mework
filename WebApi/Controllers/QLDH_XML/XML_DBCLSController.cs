using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Contract.QLDH_XML.XML_DBCLSs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_DBCLS/")]
    [AllowAnonymous]

    public class XML_DBCLSController
    {
        private XML_DBCLSService _xml_dbclsService;
        public XML_DBCLSController(XML_DBCLSService xml_dbclsService)
        {
            _xml_dbclsService = xml_dbclsService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_DBCLSDto> CreateAsync(CreateUpdateXML_DBCLSDto input)
        {
            return await _xml_dbclsService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_DBCLSDto> UpdateAsync(CreateUpdateXML_DBCLSDto input, string malk)
        {
            return  await _xml_dbclsService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_dbclsService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<XML_DBCLSDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_dbclsService.GetListAsync(filter);
        }
	}
}