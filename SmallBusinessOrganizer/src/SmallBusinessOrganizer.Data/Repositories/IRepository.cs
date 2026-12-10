using System.Linq.Expressions;
using SmallBusinessOrganizer.Data.Entities;

namespace SmallBusinessOrganizer.Data.Repositories;

/// <summary>Generic repository (Repository pattern) for simple CRUD over entities.</summary>
public interface IRepository<T> where T : BaseEntity
{
    IQueryable<T> Query();
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> ListAsync(Expression<Func<T, bool>>? filter = null);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}
