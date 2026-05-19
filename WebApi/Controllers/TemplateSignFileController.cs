using Application.TemplateSignFiles;
using Contract;
using Contract.TemplateSignFiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/template-sign-files/")]
    [Authorize]
    public class TemplateSignFileController : ITemplateSignFileService
    {
        private TemplateSignFileService _templateSignFileService;

        public TemplateSignFileController(TemplateSignFileService templateSignFileService)
        {
            _templateSignFileService = templateSignFileService;
        }

        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<bool>> CreateAsync(TemplateSignFileRequest input)
        {
            return await _templateSignFileService.CreateAsync(input);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ApiResponseBase<bool>> DeleteAsync(Guid id)
        {
            return await _templateSignFileService.DeleteAsync(id);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ApiResponseBase<TemplateSignFileWithNavigationPropertiesDto>> GetById(
            Guid id
        )
        {
            return await _templateSignFileService.GetById(id);
        }

        [HttpPost]
        [Route("list")]
        public async Task<ApiResponseBase<List<TemplateSignFileDto>>> GetListAsync(
            TemplateSignFilePagingDto req
        )
        {
            return await _templateSignFileService.GetListAsync(req);
        }

        [HttpPost]
        [Route("update")]
        public async Task<ApiResponseBase<bool>> UpdateAsync(TemplateSignFileRequest input)
        {
            return await _templateSignFileService.UpdateAsync(input);
        }
    }
}
