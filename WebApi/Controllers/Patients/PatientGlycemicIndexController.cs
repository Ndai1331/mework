using Application.Patients.PatientGlycemicIndexs;
using Contract;
using Contract.Patients.PatientGlycemicIndexs;
using Domain.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers.Patients
{
    [ApiController]
    [Route("api/patient-glycemic-indexs/")]
    [Authorize]
    public class PatientGlycemicIndexController
    {
        private readonly PatientGlycemicIndexService _patientGlycemicIndexService;

        public PatientGlycemicIndexController(PatientGlycemicIndexService patientGlycemicIndexService)
        {
            _patientGlycemicIndexService = patientGlycemicIndexService;
        }

        [HttpPost]
        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> CreateAsync(CreateUpdatePatientGlycemicIndexDto input)
        {
            return await _patientGlycemicIndexService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> DeleteAsync(Guid id)
        {
            return await _patientGlycemicIndexService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListAsync()
        {
            return await _patientGlycemicIndexService.GetListAsync();
        }
        
        [HttpGet]
        [Route("{patientId}")]
        public async Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListAsync(Guid patientId)
        {
            Expression<Func<PatientGlycemicIndex, bool>> expression = s => s.PatientId == patientId && s.IsDeleted == false;

            return await _patientGlycemicIndexService.GetListAsync(expression);
        }

        [HttpPost]
        [Route("filter")]
        public async Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListPagingAsync(PatientGlycemicIndexFilterPagingDto filterPaging)
        {
            return await _patientGlycemicIndexService.GetListPagingAsync(filterPaging);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<PatientGlycemicIndexDto>> UpdateAsync(CreateUpdatePatientGlycemicIndexDto input, Guid id)
        {
            return await _patientGlycemicIndexService.UpdateAsync(input, id);
        }
    }
}
