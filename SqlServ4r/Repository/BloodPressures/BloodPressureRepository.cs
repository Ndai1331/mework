using System;
using Domain.BloodPressures;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;
using System.Linq;

namespace SqlServ4r.Repository.BloodPressures
{
    public class BloodPressureRepository  : GenericRepository<BloodPressure, Guid>, ITransientDependency
    {
        public BloodPressureRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}