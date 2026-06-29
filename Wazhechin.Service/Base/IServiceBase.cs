using Wazhechin.Common;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model.Base;

namespace Wazhechin.Service.Base;

public interface IServiceBase<T> where T : BaseEntity
{
    //CRUD
    Task<Result> CreateAsync(T? entity);
    Task<Result> UpdateAsync(T? entity);
    Task<Result> DeleteAsync(int id);
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<Result> SaveChangesAsync();
    Task<Result> SaveChangesAsync(T? entity);
}

public class ServiceBase<TEntity, TRepo>(IUnitOfWork unitOfWork) : IServiceBase<TEntity>
    where TEntity : BaseEntity, new()
    where TRepo : class, IBaseRepository<TEntity>
{
    protected readonly TRepo Repo = unitOfWork.GetCustomRepository<TRepo>();

    public virtual async Task<Result> CreateAsync(TEntity? entity)
    {
        if (entity == null) return Result.Failure("موجودیت نمی‌تواند خالی باشد.");
        return await Repo.CreateAsync(entity);
    }

    public virtual async Task<Result> UpdateAsync(TEntity? entity)
    {
        if (entity == null) return Result.Failure("موجودیت نمی‌تواند خالی باشد.");
        return await Repo.UpdateAsync(entity);
    }

    public virtual async Task<Result> DeleteAsync(int id) => await Repo.DeleteAsync(id);

    public virtual async Task<TEntity?> GetByIdAsync(int id) => await Repo.GetByIdAsync(id);

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync() => await Repo.GetAllAsync();

    public virtual async Task<Result> SaveChangesAsync() => await Repo.SaveChangesAsync();
    public async Task<Result> SaveChangesAsync(TEntity? entity)
    {
        if (entity == null) return Result.Failure("موجودیت نمی‌تواند خالی باشد.");
        return entity.Id == 0 
            ? await CreateAsync(entity) 
            : await UpdateAsync(entity);
    }
}