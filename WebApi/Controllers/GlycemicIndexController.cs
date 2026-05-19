using Application.GlycemicIndexs;
using Contract.GlycemicIndexs;
using Contract.GlycemicIndexServices;
using Domain.GlycemicIndexs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;

namespace WebApi.Controllers
{
	[ApiController]
    [Route("api/glycemicIndexs/")]
    [Authorize]
	public class GlycemicIndexController : IGlycemicIndexService
    {
        private GlycemicIndexService _glycemicIndexService;
        public GlycemicIndexController(GlycemicIndexService glycemicIndexService)
        {
            _glycemicIndexService = glycemicIndexService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<GlycemicIndexDto> CreateAsync(CreateUpdateGlycemicIndexDto input)
        {
            return await _glycemicIndexService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<GlycemicIndexDto> UpdateAsync(CreateUpdateGlycemicIndexDto input, Guid id)
        {
            return  await _glycemicIndexService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _glycemicIndexService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<List<GlycemicIndexDto>> GetListAsync()
        {
            return await _glycemicIndexService.GetListAsync();
		}

		//[HttpGet]
		//[Route("{patientId}")]
		//public async Task<List<GlycemicIndexDto>> GetListAsync(string patientId)
		//{
		//	if (!Guid.TryParse(patientId, out Guid idValue))
		//	{
		//		idValue = Guid.Empty;
		//	}

		//	Expression<Func<GlycemicIndex, bool>> expression = s => s.PatientId == idValue;

		//	return await _glycemicIndexService.GetListAsync(expression);
		//}
	}
}