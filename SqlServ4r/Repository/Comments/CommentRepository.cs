using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Comments;
using Domain.Identity.Users;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.Helper;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Comments
{
    public class CommentRepository : GenericRepository<Comment, Guid>, ITransientDependency
    {
        public CommentRepository([NotNull] DreamContext context) : base(context)
        {
        }

        public async Task<List<CommentWithNavProperties>> GetListWithNavProperties(Guid? taskId = null)
        {
          var query =  _context.Comments
              .WhereIf(taskId.HasValue,x => x.DestinationId == taskId)
                .Include(x => x.User)
              .OrderByDescIf(true,x=>x.CreationDate)
              .Select(x => new CommentWithNavProperties()
                {
                    User = new UserIdentity(){Id = x.User.Id , FullName =$"{x.User.FirstName}{x.User.LastName}"},
                    Comment = x
                });
          
          return await query.ToListAsync();
        }
        
        
        
    }
}