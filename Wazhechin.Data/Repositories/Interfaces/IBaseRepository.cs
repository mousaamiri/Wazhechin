using System.Linq.Expressions;
using Wazhechin.Common;
using Wazhechin.Model.Base;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface IBaseRepository<T> : IAsyncDisposable where T : BaseEntity, new()
{
    Task<T?> GetByIdAsync(int entityId, Func<IQueryable<T>, IQueryable<T>> include = null);

    Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);

    Task<IEnumerable<T>> QueryAsync(Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<T>>? include = null);

    Task<Result> CreateAsync(T entity);
    Task<Result> UpdateAsync(T entity);
    Task<Result> DeleteAsync(int entityId);
    Task<Result> SaveChangesAsync();
}