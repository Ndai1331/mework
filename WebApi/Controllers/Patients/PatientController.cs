using Application.Patients.Patients;
using Contract;
using Contract.Appointments;
using Contract.Identity.UserManager;
using Core.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Patients
{
    [ApiController]
    [Route("api/patients/")]
    [Authorize]
    public class PatientController : IPatientService
    {
        private readonly PatientService _patientService;

        public PatientController(PatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost]
        [Route("create-user-with-roles")]
        public async Task<ApiResponseBase<UserDto>> CreateUserWithNavigationPropertiesAsync(CreateUserDto input)
        {
            if (!input.Roles.Any())
                input.Roles.Add(RoleClaimEnum.PATIENT.ToString());

            return await _patientService.CreateUserWithNavigationPropertiesAsync(input);
        }

        [HttpPost]
        [Route("sign-up")]
        [AllowAnonymous]
        public async Task<ApiResponseBase<UserDto>> SignUpAsync(CreateUserDto input)
        {
            if (!input.Roles.Any())
                input.Roles.Add(RoleClaimEnum.PATIENT.ToString());

            return await _patientService.CreateUserWithNavigationPropertiesAsync(input);
        }

        [HttpPut]
        [Route("update-user-with-roles/{id}")]
        public async Task<ApiResponseBase<UserDto>> UpdateUserWithNavigationPropertiesAsync(UpdateUserDto input, Guid id)
        {
            return await _patientService.UpdateUserWithNavigationPropertiesAsync(input, id);
        }

        [HttpPost]
        public async Task<UserDto> CreateAsync(CreateUserDto input)
        {
            if (!input.Roles.Any())
                input.Roles.Add(RoleClaimEnum.PATIENT.ToString());

            return await _patientService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<UserDto> UpdateAsync(UpdateUserDto input, Guid id)
        {
            return await _patientService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<UserDto>> DeleteAsync(Guid id)
        {
            return await _patientService.DeleteAsync(id);
        }

        [HttpPost]
        [Route("filter")]
        public async Task<ApiResponseBase<List<UserDto>>> GetListByRoles(UserFilterPagingModel filter)
        {
            return await _patientService.GetListByRoles(filter);
        }

        [HttpGet]
        [Route("detail/{id}")]
        [AllowAnonymous]
        public async Task<ApiResponseBase<UserWithNavigationPropertiesDto>> GetWithNavigationProperties(Guid id)
        {
            return await _patientService.GetWithNavigationProperties(id);
        }

        [HttpGet]
        [Route("{patientId}")]
        public async Task<ApiResponseBase<List<AppointmentDto>>> GetListAppointmentByUserId(Guid patientId)
        {
            return await _patientService.GetListAppointmentByUserId(patientId);
        }
    }
}
