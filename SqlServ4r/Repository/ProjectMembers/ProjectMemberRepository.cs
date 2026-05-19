using System;
using System.Linq;
using Domain.ProjectMembers;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.ProjectMembers
{
    public class ProjectMemberRepository : GenericRepository<ProjectMember, Guid>, ITransientDependency
    {
        public ProjectMemberRepository([NotNull] DreamContext context) : base(context)
        {
        }

       
    }
}