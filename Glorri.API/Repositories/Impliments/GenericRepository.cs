using Glorri.API.Contexts;
using Glorri.API.Models.BaseModels;
using Glorri.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;

namespace Glorri.API.Repositories.Impliments
{
    public class GenericRepository<T>:IGenericRepository<T> where T : BaseEntity
    {
        readonly AppDBContext _context;

        public DbSet<T> Table => _context.Set<T>();

        public GenericRepository(AppDBContext context)
        {
            _context = context;
        }
        public async Task<bool> AddAsync(T entity)
        {
            EntityEntry entry = await _context.AddAsync(entity);
            return entry.State == EntityState.Added;
        }

        public bool Remove(T entity)
        {
            EntityEntry entry = _context.Remove(entity);
            return entry.State == EntityState.Deleted;
        }

        public bool Toggle(T entity)
        {
           entity.IsDeleted= !entity.IsDeleted;
            _context.Update(entity);
            return entity.IsDeleted;
        }

        public bool Update(T entity)
        {
            EntityEntry entry = _context.Update(entity);
            return entry.State == EntityState.Modified;
        }

        public IQueryable<T> GetAll(bool isTracking, params string[] includes)
        {
            var query = Table.AsQueryable();
            if(!isTracking) query = query.AsNoTracking();
            if (includes.Any())
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return query;
            }

        public async Task<T> GetByIdAsync(int id, bool isTracking, params string[] includes)
        {
            var query = Table.AsQueryable();
            if (!isTracking) query = query.AsNoTracking();
            if (includes.Any())
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            T entity = await query.FirstOrDefaultAsync(e => e.Id == id);
            return entity;
        }
    }
}