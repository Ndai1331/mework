using Contract.DocumentFiles;

namespace Contract.MyFiles
{
    public interface IMyFileService
    {
        Task<List<MyFileWithNavPropertiesDto>> GetListWithNavPropertiesAsync(MyFileFilter filter);
        Task<List<MyFileDto>> GetListAsync();
        Task<MyFileDto> GetAsync(Guid id);
        Task<MyFileDto> CreateAsync(CreateUpdateMyFileDto input);
        Task<MyFileDto> UpdateAsync(CreateUpdateMyFileDto input,Guid id);
        Task DeleteAsync(Guid id);
        Task DeleteByOptionsAsync(SelectedDeletionRequestDto request);
        Task UpdateDownloadCountAsync(Guid id);
        Task UpdatePrintCountAsync(Guid id);
    }
}