using Domain.Wards;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Wards
{
    public class WardRepository  : GenericRepository<Ward, Guid>, ITransientDependency
    {
        public WardRepository([NotNull] DreamContext context) : base(context)
        {
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name)
        {
            var query = from user in _context.Wards
                select new ValueTuple<bool,bool>(
                    _context.Wards.Any(x => x.Code == code && x.Code != null),
                    _context.Wards.Any(x => x.Name== name)
                );
            
            return query.FirstOrDefault();
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name,Guid id)
        {
            var query = from user in _context.Wards
                select new ValueTuple<bool,bool>(
                    _context.Wards.Any(x => x.Code == code && x.Code != null && x.Id != id),
                    _context.Wards.Any(x => x.Name== name && x.Id != id)
                );
            
            return query.FirstOrDefault();
        }
    }
}