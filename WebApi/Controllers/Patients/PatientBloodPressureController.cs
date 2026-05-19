using Application.Patients.PatientBloodPressures;
using Contract;
using Contract.Patients.PatientBloodPressures;
using Domain.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers.Patients
{
    [ApiController]
    [Route("api/patient-blood-pressures/")]
    [Authorize]
    public class PatientBloodPressureController
    {
        private readonly PatientBloodPressureService _patientBloodPressureService;

        public PatientBloodPressureController(PatientBloodPressureService patientBloodPressureService)
        {
            _patientBloodPressureService = patientBloodPressureService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<PatientBloodPressureDto>> CreateAsync(CreateUpdatePatientBloodPressureDto input)
        {
            return await _patientBloodPressureService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<PatientBloodPressureDto>> DeleteAsync(Guid id)
        {
            return await _patientBloodPressureService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListAsync()
        {
            return await _patientBloodPressureService.GetListAsync();
        }

        [HttpGet]
        [Route("{patientId}")]
        public async Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListAsync(Guid patientId)
        {
            Expression<Func<PatientBloodPressure, bool>> expression = s => s.PatientId == patientId && s.IsDeleted == false;

            return await _patientBloodPressureService.GetListAsync(expression);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<PatientBloodPressureDto>> UpdateAsync(CreateUpdatePatientBloodPressureDto input, Guid id)
        {
            return await _patientBloodPressureService.UpdateAsync(input, id);
        }

        [HttpPost]
        [Route("filters")]
        public async Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListPagingAsync(PatientBloodPressureFilterPagingDto filter)
        {
            return await _patientBloodPressureService.GetListPagingAsync(filter);
        }
    }
}
