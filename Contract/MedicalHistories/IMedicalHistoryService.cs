using Domain.MedicalHistories;
using System.Linq.Expressions;

namespace Contract.MedicalHistories
{
    public interface IMedicalHistoryService
    {
        Task<MedicalHistoryDto> CreateAsync(CreateUpdateMedicalHistoryDto input);
        Task<MedicalHistoryDto> UpdateAsync(CreateUpdateMedicalHistoryDto input, Guid id);
        Task DeleteAsync(Guid id);
        Task<List<MedicalHistoryDto>> GetListAsync(Expression<Func<MedicalHistory, bool>>? expression = null);
    }
}
