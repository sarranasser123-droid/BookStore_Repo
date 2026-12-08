using Book_Store.Data;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly DbSet<T> _set;

        public GenericRepository(AppDbContext context) => _set = context.Set<T>();

        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

        public async Task<IReadOnlyList<T>> GetAllAsync() => await _set.AsNoTracking().ToListAsync();

        public IQueryable<T> Query() => _set.AsQueryable();

        public async Task AddAsync(T entity) => await _set.AddAsync(entity);

        public void Update(T entity) => _set.Update(entity);

        public void Delete(T entity) => _set.Remove(entity);
    }
}
