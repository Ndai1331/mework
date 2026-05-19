using Core.Enum;
using Domain.TheKhacHang;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;

namespace Contract.TheKhachHang
{
    public interface IAttachFileService
    {
        Task<ApiResponseBase<AttachFileDto>> UploadDocumentFile(IFormFile file, int id, TheKHAttachFileType type);
    }
}