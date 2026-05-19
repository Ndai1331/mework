using Domain.Districts;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Districts
{
    public class DistrictRepository  : GenericRepository<District, Guid>, ITransientDependency
    {
        public DistrictRepository([NotNull] DreamContext context) : base(context)
        {
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name)
        {
            var query = from user in _context.Districts
                select new ValueTuple<bool,bool>(
                    _context.Districts.Any(x => x.Code == code && x.Code != null),
                    _context.Districts  .Any(x => x.Name== name)
                );
            
            return query.FirstOrDefault();
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name,Guid id)
        {
            var query = from user in _context.Districts
                select new ValueTuple<bool,bool>(
                    _context.Districts.Any(x => x.Code == code && x.Code != null && x.Id != id),
                    _context.Districts.Any(x => x.Name== name && x.Id != id)
                );
            
            return query.FirstOrDefault();
        }
    }
}