using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Wazhechin.Data.ContextDb;

namespace Wazhechin.Data;

public class WazhechinDesignTimeFactory:IDesignTimeDbContextFactory<WazhechinDbContext>
{
    public WazhechinDbContext CreateDbContext(string[] args)
    {
        var optionBuilder = new DbContextOptionsBuilder<WazhechinDbContext>();
        optionBuilder.UseSqlServer("Data Source=.; Initial Catalog=Wazhechin_DB; Integrated Security=true; MultipleActiveResultSets=true; TrustServerCertificate=true;");
        return new WazhechinDbContext(optionBuilder.Options);
    }
}