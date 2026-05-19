using System;
using Contract.DocumentFiles;
using Contract.MyFiles;
using WebClient.RequestHttp;

namespace WebClient.Service.MyFiles
{
    public class MyFileService : IMyFileService
    {
        public MyFileService() { }

        public async Task<List<MyFileWithNavPropertiesDto>> GetListWithNavPropertiesAsync(
            MyFileFilter filter
        )
        {
            return await RequestClient.PostAPIAsync<List<MyFileWithNavPropertiesDto>>(
                "my-file/get-list-with-nav-properties",
                filter
            );
        }

        public async Task<List<MyFileDto>> GetListAsync()
        {
            return await RequestClient.GetAPIAsync<List<MyFileDto>>("my-file");
        }

        public async Task<MyFileDto> GetAsync(Guid id)
        {
            return await RequestClient.GetAPIAsync<MyFileDto>($"my-file/{id}");
        }

        public async Task<MyFileDto> CreateAsync(CreateUpdateMyFileDto input)
        {
            return await RequestClient.PostAPIAsync<MyFileDto>("my-file", input);
        }

        public async Task<MyFileDto> UpdateAsync(CreateUpdateMyFileDto input, Guid id)
        {
            return await RequestClient.PutAPIAsync<MyFileDto>($"my-file/{id}", input);
        }

        public async Task DeleteAsync(Guid id)
        {
            await RequestClient.DeleteAPIAsync<Task>($"my-file/{id}");
        }

        public async Task DeleteByOptionsAsync(SelectedDeletionRequestDto request)
        {
            await RequestClient.PostAPIAsync<Task>("my-file/delete-by-options", request);
        }

        public async Task UpdateDownloadCountAsync(Guid id)
        {
            await RequestClient.PatchAPIAsync<Task>($"my-file/update-download-count/{id}", null);
        }

        public async Task UpdatePrintCountAsync(Guid id)
        {
            await RequestClient.PatchAPIAsync<Task>($"my-file/update-print-count/{id}", null);
        }
    }
}
