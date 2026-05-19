using Application.DoctorServices;
using Contract.DoctorServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.Doctors
{
    [ApiController]
    [Route("api/doctorInfos/service/")]
    [Authorize]
    public class DoctorServiceController
    {
        private readonly DoctorServiceService _doctorServiceService;

        public DoctorServiceController(DoctorServiceService doctorServiceService)
        {
            _doctorServiceService = doctorServiceService;
        }

        [HttpGet]
        [Route("{doctorId}")]
        [AllowAnonymous]
        public async Task<List<DoctorServiceDto>> GetListByDoctorIdAsync(Guid doctorId)
        {
            return await _doctorServiceService.GetListByDoctorIdAsync(doctorId);
        }

        [HttpGet]
        [Route("/api/doctorService/service/{serviceId}")]
        [AllowAnonymous]
        public async Task<List<DoctorServiceDto>> GetListByServiceIdAsync(Guid serviceId)
        {
            return await _doctorServiceService.GetListByServiceIdAsync(serviceId);
        }
    }
}
