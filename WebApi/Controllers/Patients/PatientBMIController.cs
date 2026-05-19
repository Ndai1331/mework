using Application.Patients.PatientBMIs;
using Contract;
using Contract.Patients.PatientBMIs;
using Domain.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers.Patients
{
    [ApiController]
    [Route("api/patient-bmis/")]
    [Authorize]
    public class PatientBMIController
    {
        private readonly PatientBMIService _patientBMIService;

        public PatientBMIController(PatientBMIService patientBMIService)
        {
            _patientBMIService = patientBMIService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<PatientBMIDto>> CreateAsync(CreateUpdatePatientBMIDto input)
        {
            return await _patientBMIService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<PatientBMIDto>> DeleteAsync(Guid id)
        {
            return await _patientBMIService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<ApiResponseBase<List<PatientBMIDto>>> GetListAsync()
        {
            return await _patientBMIService.GetListAsync();
        }
        
        [HttpGet]
        [Route("{patientId}")]
        public async Task<ApiResponseBase<List<PatientBMIDto>>> GetListAsync(Guid patientId)
        {
            Expression<Func<PatientBMI, bool>> expression = s => s.PatientId == patientId && s.IsDeleted == false;

            return await _patientBMIService.GetListAsync(expression);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<PatientBMIDto>> UpdateAsync(CreateUpdatePatientBMIDto input, Guid id)
        {
            return await _patientBMIService.UpdateAsync(input, id);
        }

        [HttpPost]
        [Route("filters")]
        public async Task<ApiResponseBase<List<PatientBMIDto>>> GetListAsync(PatientBMIFilterPagingDto filter)
        {
            return await _patientBMIService.GetListPagingAsync(filter);
        }
    }
}
