using Application.MedicalHistories;
using Contract.MedicalHistories;
using Domain.MedicalHistories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/medical-histories/")]
    [Authorize]
    public class MedicalHistoryController : IMedicalHistoryService
    {
        private readonly MedicalHistoryService _medicalHistoryService;

        public MedicalHistoryController(MedicalHistoryService medicalHistoryService)
        {
            _medicalHistoryService = medicalHistoryService;
        }

        [HttpPost]
        public async Task<MedicalHistoryDto> CreateAsync(CreateUpdateMedicalHistoryDto input)
        {
            return await _medicalHistoryService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _medicalHistoryService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("{patientId}")]
        public async Task<List<MedicalHistoryDto>> GetListAsync(string patientId)
        {
            if (!Guid.TryParse(patientId, out Guid idValue))
            {
                idValue = Guid.Empty;
            }

            Expression<Func<MedicalHistory, bool>> expression = s => s.PatientId == idValue;

            return await _medicalHistoryService.GetListAsync(expression);
        }

        [HttpGet]
        [Route("not-implement")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public Task<List<MedicalHistoryDto>> GetListAsync(Expression<Func<MedicalHistory, bool>>? expression = null)
        {
            throw new NotImplementedException();
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<MedicalHistoryDto> UpdateAsync(CreateUpdateMedicalHistoryDto input, Guid id)
        {
            return await _medicalHistoryService.UpdateAsync(input, id);
        }
    }
}
