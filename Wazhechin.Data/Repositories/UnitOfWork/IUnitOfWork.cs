namespace Wazhechin.Data.Repositories.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
	public TRepo GetCustomRepository<TRepo>() where TRepo : class;
}