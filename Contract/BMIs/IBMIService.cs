using Contract.BMIs;
using Domain.BMIs;
using System.Linq.Expressions;

namespace Contract.BMIServices
{
    public interface IBMIService
    {
        Task<BMIDto> CreateAsync(CreateUpdateBMIDto input);
        Task<BMIDto> UpdateAsync(CreateUpdateBMIDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<BMIDto>> GetListAsync(Expression<Func<BMI, bool>>? expression = null);
    }
}