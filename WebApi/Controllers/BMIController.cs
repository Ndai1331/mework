using Application.BMIs;
using Contract.BMIs;
using Contract.BMIServices;
using Domain.BMIs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers
{

	[ApiController]
    [Route("api/bmis/")]
    [Authorize]
    public class BMIController : IBMIService
    {
        private BMIService _bmiService;
        public BMIController(BMIService bmiService)
        {
            _bmiService = bmiService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<BMIDto> CreateAsync(CreateUpdateBMIDto input)
        {
            return await _bmiService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<BMIDto> UpdateAsync(CreateUpdateBMIDto input, Guid id)
        {
            return  await _bmiService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _bmiService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<List<BMIDto>> GetListAsync()
        {
            return await _bmiService.GetListAsync();
        }

		//[HttpGet]
		//[Route("{patientId}")]
		//public async Task<List<BMIDto>> GetListAsync(string patientId)
		//{
		//	if (!Guid.TryParse(patientId, out Guid idValue))
		//	{
		//		idValue = Guid.Empty;
		//	}

		//	Expression<Func<BMI, bool>> expression = s => s.PatientId == idValue;

		//	return await _bmiService.GetListAsync(expression);
		//}

		[HttpGet]
		[Route("not-implement")]
		[ApiExplorerSettings(IgnoreApi = true)]
		public Task<List<BMIDto>> GetListAsync(Expression<Func<BMI, bool>>? expression = null)
		{
			throw new NotImplementedException();
		}
	}
}