using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.UnitOfWork;

namespace Wazhechin.Infra.DependencyInjection;

public static class DependencyConfig
{
	public static void DefaultDependencyConfig(this IServiceCollection services, ConfigurationManager configurationManager)
	{
		#region //Add Repository And UnitOfWork Pattern
		//Add Db Context
		services.AddDbContextFactory<WazhechinDbContext>(options =>
			options.UseSqlServer(configurationManager.GetConnectionString(nameof(WazhechinDbContext)))
				.EnableSensitiveDataLogging()
				.EnableDetailedErrors());
		// Add Repositories
		//Notice: You cannot create DI for repositories
		// This work done by UnitOfWork

		// Add UnitOfWork
		services.AddTransient<IUnitOfWork, UnitOfWork>();

		#endregion
	}
}