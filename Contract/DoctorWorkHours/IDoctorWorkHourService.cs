namespace Contract.DoctorWorkHours
{
	public interface IDoctorWorkHourService
	{
		Task<DoctorWorkHourDto> AddAsync(CreateUpdateDoctorWorKHourDto input);
		Task<DoctorWorkHourDto> UpdateAsync(CreateUpdateDoctorWorKHourDto input, Guid id);
		Task<List<DoctorWorkHourDto>> GetListAsync();
	}
}
