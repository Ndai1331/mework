using System;
using Core.Enum;

namespace Contract.Comments
{
    public class CreateUpdateCommentDto
    {
        public Guid Id { get; set;}
        public  Guid DestinationId { get; set; }
        public DateTime CreationDate { get; set; }
        public  Guid CreatedBy { get; set; }
        public string Content { get; set; }
        public CommentContentType ContentType { get; set; }  
        public CommentType CommentType { get; set; } = CommentType.Task;  

    }
}