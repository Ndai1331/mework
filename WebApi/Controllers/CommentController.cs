using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Comments;
using Contract.Comments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/comment/")]
    [Authorize]
    public class CommentController : ICommentService
    {
        private CommentService _commentService;
        public CommentController(CommentService commentService)
        {
            _commentService = commentService;
        }
        
        [HttpPost]
        
        public async Task<CommentDto> CreateAsync(CreateUpdateCommentDto input)
        {
            return await _commentService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<CommentDto> UpdateAsync(CreateUpdateCommentDto input, Guid id)
        {
            return  await _commentService.UpdateAsync(input,id);
        }

        [HttpGet]
        [Route("destinationId={destinationId}")]
        public async Task<List<CommentWithNavPropertiesDto>> GetListByDestinationId(Guid destinationId)
        {
            return  await _commentService.GetListByDestinationId(destinationId);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(Guid id)
        {
            await _commentService.DeleteAsync(id);
        }

        [HttpGet]
        public async Task<List<CommentDto>> GetListAsync()
        {
            return await _commentService.GetListAsync();
        }

        [HttpPost]
        [Route("get-list-with-nav-properties")]
        public async Task<List<CommentWithNavPropertiesDto>> GetListWithNavProperties(CommentFilter filter)
        {
            return await _commentService.GetListWithNavProperties(filter);
        }
    }
}