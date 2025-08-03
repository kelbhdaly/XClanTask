using Domain.Contract;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddASync(TEntity entity)
        {

           await _context.Set<TEntity>().AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
           _context.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
         return  await _context.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
           return await _context.Set<TEntity>().FindAsync(id);
        }


        public void Update(TEntity entity)
        {
           _context.Update(entity);
        }
        public async Task SaveAsync()
        {
           await _context.SaveChangesAsync();
        }
    }
}
