using Application.BloodPressures;
using Contract.BloodPressures;
using Contract.BloodPressureServices;
using Domain.BloodPressures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/bloodPressures/")]
    [Authorize]
	public class BloodPressureController : IBloodPressureService
    {
        private BloodPressureService _bloodPressureService;
        public BloodPressureController(BloodPressureService bloodPressureService)
        {
            _bloodPressureService = bloodPressureService;
        }
        
        [HttpPost]
        //test pull request
        public async Task<BloodPressureDto> CreateAsync(CreateUpdateBloodPressureDto input)
        {
            return await _bloodPressureService.CreateAsync(input); 
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<BloodPressureDto> UpdateAsync(CreateUpdateBloodPressureDto input, Guid id)
        {
            return  await _bloodPressureService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _bloodPressureService.DeleteAsync(id);
        }

  //      [HttpGet]
		//[Route("{patientId}")]
  //      public async Task<List<BloodPressureDto>> GetListAsync(string patientId)
  //      {
  //          if (!Guid.TryParse(patientId, out Guid idValue))
  //          {
  //              idValue = Guid.Empty;
		//	}

  //          Expression<Func<BloodPressure, bool>> expression = s => s.PatientId == idValue;

		//	return await _bloodPressureService.GetListAsync(expression);
  //      }

        [HttpGet]
		public async Task<List<BloodPressureDto>> GetListAsync()
		{
            return await _bloodPressureService.GetListAsync(null);
        }

        [HttpGet]
		[Route("not-implement")]
        [ApiExplorerSettings(IgnoreApi = true)]
		public Task<List<BloodPressureDto>> GetListAsync(Expression<Func<BloodPressure, bool>>? expression = null)
		{
			throw new NotImplementedException();
		}
	}
}