using Application.QLDH_XML;
using Contract;
using Contract.QLDH_XML.XML_CHECKINs;
using Domain.QLDH_Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/XML_CHECKIN/")]
    [AllowAnonymous]
	public class XML_CHECKINController
    {
        private XML_CHECKINService _xml_checkinService;
        public XML_CHECKINController(XML_CHECKINService xml_checkinService)
        {
            _xml_checkinService = xml_checkinService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<XML_CHECKINDto> CreateAsync(CreateUpdateXML_CHECKINDto input)
        {
            return await _xml_checkinService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<XML_CHECKINDto> UpdateAsync(CreateUpdateXML_CHECKINDto input, string malk)
        {
            return  await _xml_checkinService.UpdateAsync(input, malk);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(string malk)
        {
            await _xml_checkinService.DeleteAsync(malk);
        }

        [HttpPost]
        [Route("get-list")]
		public async Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListAsync(XMLFilterPagingDto filter)
		{
            return await _xml_checkinService.GetListAsync(filter);
        }

        [HttpPost]
        [Route("get-list-deviceId")]
        public async Task<ApiResponseBase<List<XML_CHECKINDto>>> GetListByDeviceIdAsync(XMLFilterPagingDto filter)
        {
            return await _xml_checkinService.GetListByDeviceIdAsync(filter);
        }
    }
}