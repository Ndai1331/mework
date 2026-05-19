using Contract.ICD10s;

namespace Contract.ICD10Services
{
    public interface IICD10Service
    {
        Task<ICD10Dto> CreateAsync(CreateUpdateICD10Dto input);
        Task<ICD10Dto> UpdateAsync(CreateUpdateICD10Dto input,Guid id);
        Task DeleteAsync(Guid id);
        Task<ApiResponseBase<ICD10SearchResponseDto>> GetListAsync(BaseFilterPagingDto filter);
        

    }
}