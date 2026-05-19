using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.SendingFiles;
using Contract.DocumentFiles;
using Contract.SendingFiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/sending-file/")]
    [Authorize]
    public class SendingFileController : ISendingFileService
    {
        private SendingFileService _sendingFileService;
        
        public SendingFileController(SendingFileService sendingFileService)
        {
            _sendingFileService = sendingFileService;
        }
        
        [HttpPost]
        public Task<SendingFileDto> CreateAsync(CreateUpdateSendingFileDto input)
        {
            throw new NotImplementedException();
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<SendingFileDto> UpdateAsync(CreateUpdateSendingFileDto input, Guid id)
        {
            return await _sendingFileService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        [Route("create-list")]
        public async Task<List<SendingFileDto>> CreateListAsync(List<CreateUpdateSendingFileDto> inputs)
        {
            return await _sendingFileService.CreateListAsync(inputs);
        }

        [HttpPost]
        [Route("send-notifications-user")]
        public async Task<List<SendingFileDto>> SendNotificationForDepartmentUsersAndDefineUsers(SendingFileRequest request)
        {
            return await _sendingFileService.SendNotificationForDepartmentUsersAndDefineUsers(request);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<SendingFileDto> GetAsync(Guid id)
        {
            return await _sendingFileService.GetAsync(id);
        }

        [HttpPost]
        [Route("check-shared-with-me")]
        public async Task<DocumentFileDto> GetAndCheckSharedWithMe(CheckingSharedWithMeRequestDto request)
        {
            return await _sendingFileService.GetAndCheckSharedWithMe(request);
        }
    }
}