namespace Contract.DoctorServices
{
	public interface IDoctorServiceService
	{
		Task<List<DoctorServiceDto>> GetListByDoctorIdAsync(Guid doctorId);
	}
}
