using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Contract.Comments
{
    public interface ICommentService
    {
        Task<CommentDto> CreateAsync(CreateUpdateCommentDto input);
        Task<CommentDto> UpdateAsync(CreateUpdateCommentDto input,Guid id);
        Task<List<CommentWithNavPropertiesDto>> GetListByDestinationId(Guid destinationId);
        Task DeleteAsync(Guid id);
        Task<List<CommentDto>> GetListAsync();
        Task<List<CommentWithNavPropertiesDto>> GetListWithNavProperties(CommentFilter filter);

    }
}