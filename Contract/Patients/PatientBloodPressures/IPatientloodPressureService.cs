using Domain.Patients;
using System.Linq.Expressions;

namespace Contract.Patients.PatientBloodPressures
{
    public interface IPatientloodPressureService
    {
        Task<ApiResponseBase<PatientBloodPressureDto>> CreateAsync(CreateUpdatePatientBloodPressureDto input);
        Task<ApiResponseBase<PatientBloodPressureDto>> UpdateAsync(CreateUpdatePatientBloodPressureDto input, Guid id);
        Task<ApiResponseBase<PatientBloodPressureDto>> DeleteAsync(Guid id);
        Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListAsync(Expression<Func<PatientBloodPressure, bool>>? expression = null);
        Task<ApiResponseBase<List<PatientBloodPressureDto>>> GetListPagingAsync(PatientBloodPressureFilterPagingDto filterPaging);
    }
}
