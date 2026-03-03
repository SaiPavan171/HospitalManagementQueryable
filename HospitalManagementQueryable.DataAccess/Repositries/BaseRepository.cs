using HospitalManagementQueryable.DataAccess.Context;
using HospitalManagementQueryable.Interfaces.IRepositries;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementQueryable.DataAccess.Repositries
{
    public class BaseRepository<T>: IGenericRepository<T> where T :class
    {
        protected readonly AppDbContext _context;
        public BaseRepository(AppDbContext context)
        {
            _context = context; 
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await  _context.Set<T>().ToListAsync();    
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task DeleteAsync(T Entity)
        {
            _context.Set<T>().Remove(Entity);

            await _context.SaveChangesAsync();
        }
        public async Task CreateAsync(T Entity)
        {
            await _context.Set<T>().AddAsync(Entity);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(T Entity)
        {
            _context.Set<T>().Update(Entity);
            await _context.SaveChangesAsync();
        }
        public IQueryable<T> Query()
        {
            return  _context.Set<T>().AsQueryable();
        }
    }
}
