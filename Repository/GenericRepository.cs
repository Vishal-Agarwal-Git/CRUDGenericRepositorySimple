using CRUDGenericRepositorySimple.Data;
using Microsoft.EntityFrameworkCore;

namespace CRUDGenericRepositorySimple.Repository
{
    public class GenericRepository<T>:IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext context;
        private readonly DbSet<T> _dbset;
        public GenericRepository(ApplicationDbContext _context)
        {
            context = _context;
            _dbset = context.Set<T>();
        }
        public async Task<T> AddAsync(T entity)
        {
            try
            {
                await _dbset.AddAsync(entity);
                await context.SaveChangesAsync();
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new ApplicationException("An error occured while adding the entity.", ex);
            }
        }

        public async Task<bool> RemoveAsync(int id)
        {
            try
            {
                var entity = await _dbset.FindAsync(id);
                if (entity == null)
                {
                    return false;
                }
                _dbset.Remove(entity);
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                throw new ApplicationException("An error occured while deleting the entity.", ex);
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                return await _dbset.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occured while retriving entities.", ex);
            }
        }

        public async Task<T> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _dbset.FindAsync(id);
                if (entity == null)
                {
                    throw new KeyNotFoundException($"Entity with Id {id} not found.");
                }
                return entity;
            }
            catch (Exception ex)
            {

                throw new ApplicationException("A database error occured while retrieving the entity.", ex);
            }
        }

        public async Task<T> UpdateAsync(T entity)
        {
            try
            {
                _dbset.Attach(entity);
                context.Entry(entity).State = EntityState.Modified;
                await context.SaveChangesAsync();
                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ApplicationException("A concurrency error occure while updating the entity.", ex);
            }
        }
    }
}
