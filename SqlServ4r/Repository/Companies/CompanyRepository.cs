using System;
using Domain.Countrys;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;
using System.Linq;
using Domain.Companies;

namespace SqlServ4r.Repository.Companies
{
    public class CompanyRepository  : GenericRepository<Company, Guid>, ITransientDependency
    {
        public CompanyRepository([NotNull] DreamContext context) : base(context)
        {
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name)
        {
            var query = from user in _context.Countrys
                select new ValueTuple<bool,bool>(
                    _context.Countrys.Any(x => x.Code == code && x.Code != null),
                    _context.Countrys.Any(x => x.Name== name)
                );
            
            return query.FirstOrDefault();
        }
        
        public (bool ExistCode, bool ExistName) CheckDuplicateInformation(string code, string name,Guid id)
        {
            var query = from user in _context.Countrys
                select new ValueTuple<bool,bool>(
                    _context.Countrys.Any(x => x.Code == code && x.Code != null && x.Id != id),
                    _context.Countrys.Any(x => x.Name== name && x.Id != id)
                );
            
            return query.FirstOrDefault();
        }
    }
}