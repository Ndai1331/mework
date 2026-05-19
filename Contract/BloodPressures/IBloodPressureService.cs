using Contract.BloodPressures;
using Domain.BloodPressures;
using System.Linq.Expressions;

namespace Contract.BloodPressureServices
{
    public interface IBloodPressureService
    {
        Task<BloodPressureDto> CreateAsync(CreateUpdateBloodPressureDto input);
        Task<BloodPressureDto> UpdateAsync(CreateUpdateBloodPressureDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<BloodPressureDto>> GetListAsync(Expression<Func<BloodPressure, bool>>? expression = null);
    }
}