using Application.Uploads;
using Contract.Files;
using Contract.Uploads;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/upload/")]
    public class UploadController
    {
        private UploadService _uploadService;

        public UploadController(UploadService uploadService)
        {
            _uploadService = uploadService;
        }

        [HttpPost]
        [Route("create-static-file")]
        public async Task<Guid> CreateStaticFile(CreateUpdateStaticFileDto input)
        {
            return await _uploadService.CreateStaticFile(input);
        }

        [HttpPost]
        [Route("save-image")]
        public async Task<FileDto> UploadImage([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadImage(files[0]);
        }

        [HttpPost]
        [Route("save-post-image")]
        public async Task<FileDto> UploadPostImage( IFormFile file)
        {
            return await _uploadService.UploadImage(file);
        }


        [HttpPost]
        [Route("save-images")]
        public async Task<List<Guid>> UploadImages([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadImages(files);
        }

        [HttpPost]
        [Route("save-task-files")]
        public async Task<List<Guid>> UploadTaskFiles([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadTaskFiles(files);
        }

        [HttpPost]
        [Route("save-user-avatar")]
        public async Task<UploadFileURLDto> UploadUserAvatar([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadUserAvatar(files[0]);
        }

        [HttpPost]
        [Route("save-user-sign-image")]
        public async Task<UploadFileURLDto> UploadUserSignImage([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadUserSignImageFile(files[0]);
        }

        [HttpPost]
        [Route("save-greeting-card")]
        public async Task<UploadFileURLDto> UploadGreetingCard([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadGreetingCard(files[0]);
        }

        [HttpPost]
        [Route("save-user-review-img")]
        public async Task<UploadFileURLDto> UploadUserReviewImg(IFormFileCollection files)
        {
            return await _uploadService.UploadUserReviewImg(files[0]);
        }

        [HttpPost]
        [Route("save-image1")]
        public async Task<Guid> UploadImage1([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadImage1(files[0]);
        }

        [HttpPost]
        [Route("save-excel-file-of-users")]
        public async Task<FileDto> UploadExcelFileOfUsers(IFormFileCollection files)
        {
            return await _uploadService.UploadExcelFileOfUsers(files[0]);
        }

        [HttpPost]
        [Route("save-document-file")]
        public async Task<FileDto> UploadDocumentFile(IFormFileCollection files)
        {
            return await _uploadService.UploadDocumentFile(files[0]);
        }

        [HttpPost]
        [Route("save-any-file")]
        public async Task<FileDto> UploadAnyDocumentFile([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadAnyDocumentFile(files[0]);
        }

        [HttpPost]
        [Route("save-any-files")]
        public async Task<List<Guid>> UploadAnyDocumentFiles([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadAnyDocumentFiles(files);
        }

        [HttpPost]
        [Route("save-any-files-return-file-dto")]
        public async Task<List<FileDto>> UploadAnyFiles([FromForm] IFormFileCollection files)
        {
            return await _uploadService.UploadAnyFiles(files);
        }


        [HttpPost]
        [Route("save-document-bytes/{fileName}")]
        public async Task<FileDto> UploadDocumentBytes([FromBody] byte[] bytes, string fileName)
        {
            return await _uploadService.UploadDocumentBytes(bytes, fileName);
        }

    }
}
