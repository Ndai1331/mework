using Domain.AppConfigs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SqlServ4r.EntityFramework;
using System.Linq.Expressions;

namespace SqlServ4r.RepGenerationPatten
{
    public interface IQLDHGenericRepository<T> where T : class

    {
        Task<T?> GetAsync(Expression<Func<T, bool>> expression);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        Task<List<T>> GetListAsync(Expression<Func<T, bool>> expression);
        Task<List<T>> ToListAsync();
        List<T> ToList();
        Task<long> GetCountAsync();
        void Update(T entity, bool save = true);
        Task UpdateAsync(T entity, bool save = true);
        void UpdateRange(IEnumerable<T> entities, bool save = true);
        void Add(T entity, bool save = true);
        Task<EntityEntry<T>> InsertAsync(T entity, bool save = true);
        Task AddAsync(T entity, bool save = true);
        Task AddRangeAsync(IEnumerable<T> entities, bool save = true);
        void Remove(T entity, bool save = true);
        void RemoveRange(IEnumerable<T> entities, bool save = true);
        void Save();
        void SaveAsync();
    }

    public class QLDHGenericRepository<T> : IQLDHGenericRepository<T> where T : class
    {
        protected readonly QLDHContext _context;
        public QLDHGenericRepository(QLDHContext context)
        {
            _context = context;

        }

        public DbSet<T> GetQueryable()
        {
            return _context.Set<T>();
        }


        public async Task<T?> GetAsync(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().SingleOrDefaultAsync(expression);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(expression);
        }

        public async Task<List<T>> GetListAsync(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().Where(expression).ToListAsync();
        }

        
        public async Task<List<T>> ToListAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public List<T> ToList()
        {
            return _context.Set<T>().ToList();
        }

        public async Task<long> GetCountAsync()
        {
            return await _context.Set<T>().CountAsync();
        }

        public void Update(T entity,bool save = true)
        {
            _context.Set<T>().Update(entity);
            if (save)
            {
                _context.SaveChanges();
            }
        }
        
        public async Task UpdateAsync(T entity,bool save = true)
        {
            _context.Set<T>().Update(entity);
            if (save)
            {
                await _context.SaveChangesAsync();
            }
        }

        public void UpdateRange(IEnumerable<T> entities,bool save = true)
        {
            _context.Set<T>().UpdateRange(entities);
            if (save)
            {
                _context.SaveChanges();
            }
        }

        public void Add(T entity,bool save = true)
        {   
            _context.Set<T>().Add(entity);
            if (save)
            {
                _context.SaveChanges();
            }
        }

        public async Task<EntityEntry<T>> InsertAsync(T entity,bool save = true)
        {
           var item =  await _context.Set<T>().AddAsync(entity);
           if (save)
           {
               await _context.SaveChangesAsync();
           }
            return item;
        }

        public async Task AddAsync(T entity,bool save = true)
        {
            await _context.Set<T>().AddAsync(entity);
            if (save)
            {
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddRangeAsync(IEnumerable<T> entities,bool save = true)
        {
            await _context.Set<T>().AddRangeAsync(entities);
            if (save)
            {
                await _context.SaveChangesAsync();
            }
        }

        public void Remove(T entity,bool save = true)
        {
            _context.Set<T>().Remove(entity);
            if (save)
            {
                 _context.SaveChanges();
            }
        }

        public void RemoveRange(IEnumerable<T> entities,bool save = true)
        {
            _context.Set<T>().RemoveRange(entities);
            if (save)
            {
                 _context.SaveChanges();
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void SaveAsync()
        {
            _context.SaveChangesAsync();
        }
    }
}