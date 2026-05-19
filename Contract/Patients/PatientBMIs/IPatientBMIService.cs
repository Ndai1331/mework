using Domain.Patients;
using System.Linq.Expressions;

namespace Contract.Patients.PatientBMIs
{
    public interface IPatientBMIService
    {
        Task<ApiResponseBase<PatientBMIDto>> CreateAsync(CreateUpdatePatientBMIDto input);
        Task<ApiResponseBase<PatientBMIDto>> UpdateAsync(CreateUpdatePatientBMIDto input, Guid id);
        Task<ApiResponseBase<PatientBMIDto>> DeleteAsync(Guid id);
        Task<ApiResponseBase<List<PatientBMIDto>>> GetListAsync(Expression<Func<PatientBMI, bool>>? expression = null);
        Task<ApiResponseBase<List<PatientBMIDto>>> GetListPagingAsync(PatientBMIFilterPagingDto filterPaging);
    }
}
