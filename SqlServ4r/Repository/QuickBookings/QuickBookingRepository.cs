using System;
using System.Collections.Generic;
using Contract.QuickBookings;
using Domain.QuickBookings;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SqlServ4r.Repository.QuickBookings
{
    public class QuickBookingRepository  : GenericRepository<QuickBooking, Guid>, ITransientDependency
    {
        public QuickBookingRepository([NotNull] DreamContext context) : base(context)
        {
        }
    }
}