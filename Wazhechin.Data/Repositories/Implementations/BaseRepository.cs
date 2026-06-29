using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model.Base;

namespace Wazhechin.Data.Repositories.Implementations;

public class BaseRepository<T>(WazhechinDbContext context) : IBaseRepository<T>
    where T : BaseEntity, new()
{
    protected readonly WazhechinDbContext Context = context;

    public async Task<T?> GetByIdAsync(int entityId) =>
        await Context.Set<T>().AsNoTracking().FirstOrDefaultAsync(e => e.Id == entityId);

    public async Task<IEnumerable<T>> GetAllAsync() =>
        await Context.Set<T>().AsNoTracking().ToListAsync();

    public async Task<IEnumerable<T>> QueryAsync(Expression<Func<T, bool>> predicate) =>
        await Context.Set<T>().AsNoTracking().Where(predicate).ToListAsync();


    public async Task<T?> GetByIdAsync(int entityId, Func<IQueryable<T>, IQueryable<T>> include = null)
    {
        IQueryable<T> query = Context.Set<T>().AsNoTracking();
        if (include is not null)
        {
            query = include(query);
        }
        return await query.FirstOrDefaultAsync(e => e.Id == entityId);

    }

    public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
    {
        var query = Context.Set<T>().AsNoTracking();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<T>> QueryAsync(Expression<Func<T, bool>> predicate, 
        Func<IQueryable<T>, IQueryable<T>>? include = null)
    {
        var query = Context.Set<T>().AsNoTracking().Where(predicate);
        if (include is not null)
            query = include(query);
        return await query.ToListAsync();
    }

    public async Task<Result> CreateAsync(T? entity)
    {
        if (entity == null) return Result.Failure("موجودیت نمی‌تواند خالی باشد.");
        try
        {
            await Context.Set<T>().AddAsync(entity);
            return await SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در ایجاد: {ex.Message}");
        }
    }

    public async Task<Result> UpdateAsync(T? entity)
    {
        if (entity == null) return Result.Failure("موجودیت نمی‌تواند خالی باشد.");
        try
        {
            Context.Entry(entity).State = EntityState.Modified;
            return await SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در به‌روزرسانی: {ex.Message}");
        }
    }

    public async Task<Result> DeleteAsync(int entityId)
    {
        try
        {
            var entity = await GetByIdAsync(entityId);
            if (entity == null) return Result.Failure("موجودیت یافت نشد.");
            Context.Set<T>().Remove(entity);
            return await SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در حذف: {ex.Message}");
        }
    }

    public async Task<Result> SaveChangesAsync()
    {
        try
        {
            await Context.SaveChangesAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در ذخیره تغییرات: {ex.Message}");
        }
    }

    public async ValueTask DisposeAsync() => await Context.DisposeAsync();
}