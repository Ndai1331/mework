using System;
using Domain.TaskFiles;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.TaskFiles
{
    public class TaskFileRepository : GenericRepository<TaskFile, Guid>, ITransientDependency
    {
        public TaskFileRepository([NotNull] DreamContext context) : base(context)
        {
        }
        
        
        
    }
}