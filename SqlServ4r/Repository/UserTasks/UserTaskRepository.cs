using System;
using Domain.UserTasks;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.UserTasks
{
    public class UserTaskRepository : GenericRepository<UserTask, Guid>, ITransientDependency
    {
        public UserTaskRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}