using Application.DoctorWorkHours;
using Contract.DoctorWorkHours;
using Domain.DoctorWorkHours;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers.Doctors
{
    [ApiController]
    [Route("api/doctorInfos/work-hour/")]
    [Authorize]
    public class DoctorWorkHourController
    {
        private readonly DoctorWorkHourService _doctorWorkHourService;

        public DoctorWorkHourController(DoctorWorkHourService doctorWorkHourService)
        {
            _doctorWorkHourService = doctorWorkHourService;
        }

        [HttpGet]
        [Route("{doctorId}")]
        [AllowAnonymous]
        public async Task<List<DoctorWorkHourDto>> GetListByDoctorIdAsync(Guid doctorId)
        {
            Expression<Func<DoctorWorkHour, bool>> expression = s => s.DoctorId == doctorId && s.IsDeleted == false;

            return await _doctorWorkHourService.GetListAsync(expression);
        }
    }
}
