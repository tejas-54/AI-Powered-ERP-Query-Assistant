using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ERPQueryTool.API.Data;

public class ERPContextFactory : IDesignTimeDbContextFactory<ERPContext>
{
    public ERPContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ERPContext>();
        optionsBuilder.UseSqlite("Data Source=Data/erp.db");
        return new ERPContext(optionsBuilder.Options);
    }
}