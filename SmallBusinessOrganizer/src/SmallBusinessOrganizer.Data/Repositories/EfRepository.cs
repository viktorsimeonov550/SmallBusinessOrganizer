using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SmallBusinessOrganizer.Data.Entities;

namespace SmallBusinessOrganizer.Data.Repositories;

public class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly ApplicationDbContext _db;

    public EfRepository(ApplicationDbContext db) => _db = db;

    public IQueryable<T> Query() => _db.Set<T>();

    public Task<T?> GetByIdAsync(int id) => _db.Set<T>().FirstOrDefaultAsync(e => e.Id == id);

    public Task<List<T>> ListAsync(Expression<Func<T, bool>>? filter = null)
        => (filter == null ? _db.Set<T>() : _db.Set<T>().Where(filter)).ToListAsync();

    public Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) => _db.Set<T>().AnyAsync(predicate);

    public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);

    public void Update(T entity) => _db.Set<T>().Update(entity);

    public void Remove(T entity) => _db.Set<T>().Remove(entity);

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
