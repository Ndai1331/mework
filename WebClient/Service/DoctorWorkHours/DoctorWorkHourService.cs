using Contract.DoctorWorkHours;
using WebClient.RequestHttp;

namespace WebClient.Service.DoctorWorkHours
{
	public class DoctorWorkHourService : IDoctorWorkHourService
	{
		public Task<DoctorWorkHourDto> AddAsync(CreateUpdateDoctorWorKHourDto input)
		{
			throw new NotImplementedException();
		}

		public async Task<List<DoctorWorkHourDto>> GetListAsync(Guid doctorId)
		{
			return await RequestClient.GetAPIAsync<List<DoctorWorkHourDto>>($"doctorWorkHours/{doctorId}");
		}

		public Task<DoctorWorkHourDto> UpdateAsync(CreateUpdateDoctorWorKHourDto input, Guid id)
		{
			throw new NotImplementedException();
		}

		Task<List<DoctorWorkHourDto>> IDoctorWorkHourService.GetListAsync()
		{
			throw new NotImplementedException();
		}
	}
}
