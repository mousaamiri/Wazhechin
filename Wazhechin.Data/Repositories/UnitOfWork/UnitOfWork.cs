using Microsoft.EntityFrameworkCore;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Implementations;
using Wazhechin.Data.Repositories.Interfaces;

namespace Wazhechin.Data.Repositories.UnitOfWork;

public class UnitOfWork(IDbContextFactory<WazhechinDbContext> contextFactory) : IUnitOfWork
{
	public IDbContextFactory<WazhechinDbContext> ContextFactory { get; } = contextFactory;
	private readonly Dictionary<Type, object> _repositories = new();
	
	public TRepo GetCustomRepository<TRepo>() where TRepo : class
	{
		if (!_repositories.ContainsKey(typeof(TRepo)))
		{
			var context = ContextFactory.CreateDbContext();
			_repositories[typeof(TRepo)] = typeof(TRepo) switch
			{
				var t when t == typeof(IBookRepository) => new BookRepository(context),
				var t when t == typeof(IBookCategoryRepository) => new BookCategoryRepository(context),
				var t when t == typeof(IAuthorRepository) => new AuthorRepository(context),
				var t when t == typeof(IMemberRepository)=> new MemberRepository(context),
				var t when t == typeof(IBookAuthorRepository)=> new BookAuthorRepository(context),
				var t when t == typeof(ILoanRepository)=> new LoanRepository(context),
				//var t when t == typeof(IMemberAddressRepository) => new MemberAddressRepository(context),
				//var t when t == typeof(ILendingRepository) => new LendingRepository(context),
				var t when t == typeof(IDashboardRepository) => new DashboardRepository(context),
				var t when t == typeof(IUserRepository) => new UserRepository(context),
				_ => throw new NotImplementedException($"Custom repository of type {typeof(TRepo)} " +
				                                       $"not implemented.")
			};
		}

		return _repositories[typeof(TRepo)] as TRepo ??
			   throw new InvalidOperationException($"Repository of type {typeof(TRepo)} not found.");
	}


	public void Dispose()
	{
		foreach (var repo in _repositories.Values)
		{
			if (repo is IDisposable disposable)
				disposable.Dispose();
		}
	}
}