using Contract.DoctorWorkHours;
using Core.Const;
using Core.Exceptions;
using Domain.DoctorWorkHours;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.DoctorWorkHours;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.DoctorWorkHours
{
	public class DoctorWorkHourService : ServiceBase, IDoctorWorkHourService, ITransientDependency
	{
		private readonly DoctorWorkHourRepository _doctorWorkHourRepository;

		public DoctorWorkHourService(DoctorWorkHourRepository doctorWorkHourRepository)
		{
			_doctorWorkHourRepository = doctorWorkHourRepository;
		}

		public async Task<DoctorWorkHourDto> AddAsync(CreateUpdateDoctorWorKHourDto input)
		{
			var workHour = ObjectMapper.Map<DoctorWorkHour>(input);

			await _doctorWorkHourRepository.AddAsync(workHour);

			return ObjectMapper.Map<DoctorWorkHourDto>(workHour);
		}

		public async Task<List<DoctorWorkHourDto>> GetListAsync()
		{
			var workHours = await _doctorWorkHourRepository.GetQueryable().Include(x => x.Doctor).ToListAsync();
			return ObjectMapper.Map<List<DoctorWorkHour>, List<DoctorWorkHourDto>>(workHours);
		}
		
		public async Task<List<DoctorWorkHourDto>> GetListAsync(Expression<Func<DoctorWorkHour, bool>>? expression)
		{
			List<DoctorWorkHour> workHours;

			if (expression == null) 
				workHours = await _doctorWorkHourRepository.GetQueryable().Include(x => x.Doctor).OrderBy(x => x.DaysOfWeek).ToListAsync();
			else
				workHours = await _doctorWorkHourRepository.GetQueryable().Include(x => x.Doctor).Where(expression).OrderBy(x => x.DaysOfWeek).ToListAsync();

			return ObjectMapper.Map<List<DoctorWorkHour>, List<DoctorWorkHourDto>>(workHours);
		}

		public async Task<DoctorWorkHourDto> UpdateAsync(CreateUpdateDoctorWorKHourDto input, Guid id)
		{
			var workHour = await _doctorWorkHourRepository.FirstOrDefaultAsync(x => x.Id == id);

			if (workHour == null)
				throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);

			var entity = ObjectMapper.Map(input, workHour);

			await _doctorWorkHourRepository.UpdateAsync(entity);

			return ObjectMapper.Map<DoctorWorkHourDto>(entity);
		}
	}
}
