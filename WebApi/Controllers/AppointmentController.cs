using Application.Appointments;
using Contract;
using Contract.Appointments;
using Contract.AppointmentServices;
using Core.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/appointments/")]
    [Authorize]
    public class AppointmentController : IAppointmentService
    {
        private AppointmentService _appointmentService;
        public AppointmentController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        //test pull request
        public async Task<ApiResponseBase<AppointmentDto>> CreateAsync(CreateAppointmentDto input)
        {
            return await _appointmentService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input, Guid id)
        {
            return await _appointmentService.UpdateAsync(input, id);
        }

        [HttpPut]
        [Route("transaction/{transactionId}")]
        public async Task<ApiResponseBase<AppointmentDto>> UpdateAsync(UpdateAppointmentDto input, string transactionId)
        {
            return await _appointmentService.UpdateAsync(input, transactionId);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<AppointmentDto>> DeleteAsync(Guid id)
        {
            return await _appointmentService.DeleteAsync(id);
        }

        [HttpPost]
        [Route("filters")]
        public async Task<ApiResponseBase<List<AppointmentDto>>> GetListAsync(BaseFilterByDateTimeDto filters)
        {
            return await _appointmentService.GetListAsync(filters);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ApiResponseBase<AppointmentDto>> GetByIdAsync(Guid id)
        {
            return await _appointmentService.GetByIdAsync(id);
        }

        [HttpGet]
        [Route("services/{appointmentId}")]
        public async Task<ApiResponseBase<List<AppointmentServiceDto>>> GetServiceAppointment(Guid appointmentId)
        {
            return await _appointmentService.GetServiceAppointment(appointmentId);
        }

        [HttpPost]
        [Route("export-excel")]
        public async Task<ApiResponseBase<byte[]>> ExportExcel(BaseFilterByDateTimeDto filters)
        {
            return await _appointmentService.ExportExcel(filters);
        }
    }
}
