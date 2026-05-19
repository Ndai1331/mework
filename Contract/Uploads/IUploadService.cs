using Contract.Files;
using Microsoft.AspNetCore.Http;

namespace Contract.Uploads
{
    public interface IUploadService
    {
        public Task<Guid> CreateStaticFile(CreateUpdateStaticFileDto input);
        public Task<FileDto> UploadImage(IFormFile file);

        public Task<FileDto> UploadExcelFileOfUsers(IFormFile file);

        public Task<FileDto> UploadDocumentFile(IFormFile file);

        public Task<List<Guid>> UploadImages(IFormFileCollection files);

        public Task<List<Guid>> UploadTaskFiles(IFormFileCollection files);

        public Task<FileDto> UploadAnyDocumentFile(IFormFile file);
        public Task<List<Guid>> UploadAnyDocumentFiles(IFormFileCollection files);
        public Task<List<FileDto>> UploadAnyFiles(IFormFileCollection files);
    }
}