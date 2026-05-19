using System;
using Domain.BloodTypes;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;
using System.Linq;

namespace SqlServ4r.Repository.BloodTypes
{
    public class BloodTypeRepository  : GenericRepository<BloodType, Guid>, ITransientDependency
    {
        public BloodTypeRepository([NotNull] DreamContext context) : base(context)
        {
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name)
        {
            var query = from user in _context.BloodTypes
                select new ValueTuple<bool,bool>(
                    _context.BloodTypes.Any(x => x.Code == code && x.Code != null),
                    _context.BloodTypes.Any(x => x.Name== name)
                );
            
            return query.FirstOrDefault();
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name,Guid id)
        {
            var query = from user in _context.BloodTypes
                select new ValueTuple<bool,bool>(
                    _context.BloodTypes.Any(x => x.Code == code && x.Code != null && x.Id != id),
                    _context.BloodTypes.Any(x => x.Name== name && x.Id != id)
                );
            
            return query.FirstOrDefault();
        }
    }
}