using Application.MyFiles;
using Contract.DocumentFiles;
using Contract.MyFiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/my-file/")]
    [Authorize]
    public class MyFileController 
    {
        private IMyFileService _myFileService;

        public MyFileController(IMyFileService fileFolderService)
        {
            _myFileService = fileFolderService;
        }
        

        [HttpGet]
        [Route("{id}")]
        public async Task<MyFileDto> GetAsync(Guid id)
        {
            return await _myFileService.GetAsync(id);
        }

        [HttpPost]
        public async Task<MyFileDto> CreateAsync(CreateUpdateMyFileDto input)
        {
            return await _myFileService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<MyFileDto> UpdateAsync(CreateUpdateMyFileDto input, Guid id)
        {
            return  await _myFileService.UpdateAsync(input,id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _myFileService.DeleteAsync(id);
        }

        [HttpPost]
        [Route("delete-by-options")]
        public async Task DeleteByOptionsAsync(SelectedDeletionRequestDto request)
        {
           await  _myFileService
                .DeleteByOptionsAsync(request);
        }

        [HttpPatch]
        [Route("update-download-count/{id}")]
        public async Task UpdateDownloadCountAsync(Guid id)
        {
            await _myFileService.UpdateDownloadCountAsync(id);

        }
        
        [HttpPatch]
        [Route("update-print-count/{id}")]
        public async Task UpdatePrintCountAsync(Guid id)
        {
            await _myFileService.UpdatePrintCountAsync(id);
        }

        [HttpPost]
        [Route("get-list-with-nav-properties")]
        public async Task<List<MyFileWithNavPropertiesDto>> GetListWithNavPropertiesAsync(MyFileFilter filter)
        {
           return await _myFileService.GetListWithNavPropertiesAsync(filter);
        }

        [HttpGet]
        public async Task<List<MyFileDto>> GetListAsync()
        {
            return await _myFileService.GetListAsync();
        }
    }
}