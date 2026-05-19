using Contract;
using Contract.TheKhachHang;
using Core.Const;
using Core.Enum;
using Core.Exceptions;
using Core.Helper;
using Domain.TheKhacHang;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SqlServ4r.Repository.BMIs;
using SqlServ4r.Repository.Files;
using System.Linq.Expressions;
using System.Net;
using Volo.Abp.DependencyInjection;

namespace Application.TheKhachHangs
{
    public class AttachFileService : ServiceBase, IAttachFileService, ITransientDependency
    {
        private readonly AttachFileRepository _attachFileRepository;

        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly StaticFileRepository _fileRepository;
        public AttachFileService(AttachFileRepository attachFileRepository, IConfiguration configuration,
            IWebHostEnvironment environment,
            StaticFileRepository fileRepository)
        {
            _attachFileRepository = attachFileRepository;
            _configuration = configuration;
            _environment = environment;
            _fileRepository = fileRepository;
        }


        public async Task<ApiResponseBase<AttachFileDto>> UploadDocumentFile(IFormFile file,
        int id,
        TheKHAttachFileType type)
        {
            ApiResponseBase<AttachFileDto> response = new ApiResponseBase<AttachFileDto>();
            try
            {
                string pathBase = Path.Combine(
                _environment.WebRootPath,
                _configuration["Media:DOCUMENT_FILE"]
            );
                var fileModel = await FileHelper.UploadFile(
                    file,
                    pathBase,
                    new List<string>() { _configuration["DocumentFile:Extension"] },
                    _configuration["Media:BASE_DOCUMENT_FILE_URL"]
                );

                var existAttachFile = await _attachFileRepository.FirstOrDefaultAsync(x =>
                (
                    x.CardDepositId == (type == TheKHAttachFileType.Deposit ? id : null)
                    && x.AttachFileType == TheKHAttachFileType.Deposit
                ) || (
                    x.CardPaymentId == (type == TheKHAttachFileType.Payment ? id : null)
                    && x.AttachFileType == TheKHAttachFileType.Payment
                ));

                if (existAttachFile != null)
                {
                    _attachFileRepository.Remove(existAttachFile);
                }

                var attachFile = new AttachFile()
                {
                    CardDepositId = type == TheKHAttachFileType.Deposit ? id : null,
                    CardPaymentId = type == TheKHAttachFileType.Payment ? id : null,
                    AttachFileType = type,
                    AttachFileName = fileModel.Name,
                    File = fileModel.Url,
                };
                await _attachFileRepository.AddAsync(attachFile);
                response.Data = ObjectMapper.Map<AttachFile, AttachFileDto>(attachFile);
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.StatusCode = HttpStatusCode.InternalServerError;
            }
            return response;
        }


    }
}