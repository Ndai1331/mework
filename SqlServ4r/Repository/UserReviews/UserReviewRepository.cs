using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contract.UserReviews;
using Domain.Identity.Users;
using Domain.UserDepartments;
using Domain.UserReviews;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.UserReviews
{
    public class UserReviewRepository : GenericRepository<UserReview, Guid>, ITransientDependency
    {
        public UserReviewRepository([NotNull] DreamContext context) : base(context)
        {
        }

        public async Task<List<UserReviewWithNavigationProperties>> GetWithNavigationProperties(Guid? UserId,DateTime? from,DateTime? to)
        {

          var queryable =  _context.UserReviews
              .WhereIf(UserId.HasValue,x=>x.ReviewedPersonId == UserId)
              .WhereIf(from.HasValue && to.HasValue,
                    x => x.CreationTime >= from && x.CreationTime <= to
                )
                .Select(x => new UserReviewWithNavigationProperties()
                {
                    UserReview = x,
                    Reviewer = x.Reviewer != null ? new UserIdentity(){ Id = x.Reviewer.Id,FullName = $"{x.Reviewer.FirstName} {x.Reviewer.LastName}",UserCode = x.Reviewer.UserCode,PhoneNumber = x.Reviewer.PhoneNumber} : null,
                    ReviewedPerson = new UserIdentity(){Id = x.ReviewedPerson.Id,FullName = $"{x.ReviewedPerson.FirstName} {x.ReviewedPerson.LastName}",UserCode = x.ReviewedPerson.UserCode,PhoneNumber = x.ReviewedPerson.PhoneNumber}
                });
            
            return await queryable.ToListAsync();
    }
        
    }
}