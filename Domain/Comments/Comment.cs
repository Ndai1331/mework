using System;
using Core.Enum;
using Domain.DocumentFiles;
using Domain.Identity.Users;
using Domain.MissionTasks;

namespace Domain.Comments
{
    public class Comment
    {
       public Guid Id { get; set;}
       public  Guid DestinationId { get; set; }
       public DateTime CreationDate { get; set; } = DateTime.Now;
       public  Guid CreatedBy { get; set; }
       public string Content { get; set; }
       
       public CommentContentType ContentType { get; set; }

       public CommentType CommentType { get; set; } = CommentType.Task;  

       public User User { get; set; }
    }
    
}