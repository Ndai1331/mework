using Contract.GlycemicIndexs;
using Domain.GlycemicIndexs;
using System.Linq.Expressions;

namespace Contract.GlycemicIndexServices
{
	public interface IGlycemicIndexService
    {
        Task<GlycemicIndexDto> CreateAsync(CreateUpdateGlycemicIndexDto input);
        Task<GlycemicIndexDto> UpdateAsync(CreateUpdateGlycemicIndexDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<List<GlycemicIndexDto>> GetListAsync();
    }
}