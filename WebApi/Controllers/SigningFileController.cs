using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.SigningFiles;
using Application.SignServices;
using Contract;
using Contract.DocumentFiles;
using Contract.SigningFiles;
using Contract.SignServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/signing-file/")]
    [Authorize]
    public class SigningFileController
    {
        private ISigningFileService _signingFileService;
        private ISignService _signService;

        public SigningFileController(
            ISigningFileService signingFileService,
            ISignService signService
        )
        {
            _signingFileService = signingFileService;
            _signService = signService;
        }

        [HttpPost]
        [Route("send-notifications-user")]
        public async Task<bool> SendNotificationForDepartmentUsersAndDefineUsers(
            List<SigningFileRequest> requests
        )
        {
            return await _signingFileService.SendNotificationForDepartmentUsersAndDefineUsers(
                requests
            );
        }

        [HttpPost]
        [Route("get-list-sign-file")]
        public async Task<ApiResponseBase<SigningFileResponseDto>> GetListAsync(
            SignFileFilterPagingDto requests
        )
        {
            return await _signingFileService.GetListAsync(requests);
        }

        [HttpPost]
        [Route("sign")]
        public async Task<ApiResponseBase<DocumentFileDto>> SignFile(UserSignRequest request)
        {
            return await _signService.Sign(request);
        }

        [HttpPost]
        [Route("multiple-sign")]
        public async Task<ApiResponseBase<List<DocumentFileDto>>> MultipleSignFile(List<UserSignRequest> request)
        {
            return await _signService.SignMultifile(request);
        }

        [HttpGet]
        [Route("get-url")]
        public async Task<ApiResponseBase<string>> GetUrlSignedFile(Guid id)
        {
            return await _signingFileService.GetUrl(id);
        }
    }
}
