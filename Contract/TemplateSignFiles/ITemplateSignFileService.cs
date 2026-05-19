namespace Contract.TemplateSignFiles
{
    public interface ITemplateSignFileService
    {
        Task<ApiResponseBase<TemplateSignFileWithNavigationPropertiesDto>> GetById(Guid id);
        Task<ApiResponseBase<List<TemplateSignFileDto>>> GetListAsync(TemplateSignFilePagingDto req);
        Task<ApiResponseBase<bool>> CreateAsync(TemplateSignFileRequest input);
        Task<ApiResponseBase<bool>> UpdateAsync(TemplateSignFileRequest input);
        Task<ApiResponseBase<bool>> DeleteAsync(Guid id);
    }
}
