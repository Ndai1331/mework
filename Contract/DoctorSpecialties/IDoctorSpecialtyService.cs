namespace Contract.DoctorSpecialties
{
    public interface IDoctorSpecialtyService
    {
        Task<DoctorSpecialtyDto> UpdateAsync(CreateUpdateDoctorSpecialtyDto input, Guid id);
        Task<List<DoctorSpecialtyDto>> GetListAsync();
    }
}
