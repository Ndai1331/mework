using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Contract.Comments;
using Contract.SendingFiles;
using WebClient.RequestHttp;

namespace WebClient.Service.TaskComments
{
    public class CommentService : ICommentService
    {
        public async Task<CommentDto> CreateAsync(CreateUpdateCommentDto input)
        {
            return await RequestClient.PostAPIAsync<CommentDto>("comment/",input);

        }

        public Task<CommentDto> UpdateAsync(CreateUpdateCommentDto input, Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<List<CommentWithNavPropertiesDto>> GetListByDestinationId(Guid taskId)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<List<CommentDto>> GetListAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<List<CommentWithNavPropertiesDto>> GetListWithNavProperties(CommentFilter filter)
        {
            return await RequestClient.PostAPIAsync<List<CommentWithNavPropertiesDto>>("comment/get-list-with-nav-properties",filter);
        }
    }
}