using Domain.Patients;
using System.Linq.Expressions;

namespace Contract.Patients.PatientGlycemicIndexs
{
    public interface IPatientGlycemicIndexService
    {
        Task<ApiResponseBase<PatientGlycemicIndexDto>> CreateAsync(CreateUpdatePatientGlycemicIndexDto input);
        Task<ApiResponseBase<PatientGlycemicIndexDto>> UpdateAsync(CreateUpdatePatientGlycemicIndexDto input, Guid id);
        Task<ApiResponseBase<PatientGlycemicIndexDto>> DeleteAsync(Guid id);
        Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListAsync(Expression<Func<PatientGlycemicIndex, bool>>? expression = null);
        Task<ApiResponseBase<List<PatientGlycemicIndexDto>>> GetListPagingAsync(PatientGlycemicIndexFilterPagingDto filterPaging);
    }
}
