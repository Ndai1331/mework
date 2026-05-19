using Application.DoctorWorkHours;
using Contract.DoctorWorkHours;
using Domain.DoctorWorkHours;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace WebApi.Controllers
{
	[ApiController]
	[Route("api/doctorWorkHours/")]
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
		public async Task<List<DoctorWorkHourDto>> GetListAsync(string doctorId)
		{
			if (!Guid.TryParse(doctorId, out Guid idValue))
			{
				idValue = Guid.Empty;
			}

			Expression<Func<DoctorWorkHour, bool>> expression = s => s.DoctorId == idValue;

			return await _doctorWorkHourService.GetListAsync(expression);
		}
	}
}
