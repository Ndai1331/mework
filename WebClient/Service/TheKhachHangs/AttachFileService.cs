using Contract;
using Contract.TheKhachHang;
using Core.Enum;
using Microsoft.AspNetCore.Components.Forms;
using WebClient.RequestHttp;

namespace WebClient.Service.TheKhachHangs
{
    public class AttachFileService
    {
        public AttachFileService()
        {

        }

        public async Task<ApiResponseBase<AttachFileDto>> UploadDepositDocumentFile(IBrowserFile file, int id)
        {
            return await RequestClient.PostAPIWithFileAsync<ApiResponseBase<AttachFileDto>>(
                $"customer-card-upload/upload-document-file/{id}/{TheKHAttachFileType.Deposit}",
                file
            );
        }
        public async Task<ApiResponseBase<AttachFileDto>> UploadPaymentDocumentFile(IBrowserFile file, int id)
        {
            return await RequestClient.PostAPIWithFileAsync<ApiResponseBase<AttachFileDto>>(
                $"customer-card-upload/upload-document-file/{id}/{TheKHAttachFileType.Payment}",
                file
            );
        }
    }
}