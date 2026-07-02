using Core.Application.Interfaces.RepositoryAbstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppMonitorDbContext _db;
        protected readonly DbSet<T> _set;

        public Repository(AppMonitorDbContext db)
        {
            _db = db;
            _set = db.Set<T>();
        }

        public async Task<T?> GetByIdAsync(Guid id) => await _set.FindAsync(id);
        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
        public async Task AddAsync(T entity) => await _set.AddAsync(entity);
        public void Update(T entity) => _set.Update(entity);
        public void Delete(T entity) => _set.Remove(entity);
        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}
