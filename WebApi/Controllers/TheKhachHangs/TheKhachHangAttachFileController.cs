
using Application.TheKhachHangs;
using Contract;
using Contract.TheKhachHang;
using Core.Enum;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/customer-card-upload/")]
    [Authorize]
    public class TheKhachHangAttachFileController
    {
        private AttachFileService _attachFileService;
        public TheKhachHangAttachFileController(AttachFileService attachFileService)
        {
            _attachFileService = attachFileService;
        }

        [HttpPost]
        [Route("upload-document-file/{id}/{type}")]
        public async Task<ApiResponseBase<AttachFileDto>> UploadDocumentFile(IFormFile file, int id, TheKHAttachFileType type)
        {
            return await _attachFileService.UploadDocumentFile(file, id, type);
        }
    }
}