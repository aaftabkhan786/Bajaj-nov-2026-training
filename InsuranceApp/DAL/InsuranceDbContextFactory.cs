using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DAL;

public class InsuranceDbContextFactory : IDesignTimeDbContextFactory<InsuranceDbContext>
{
    public InsuranceDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<InsuranceDbContext>();

        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=InsuranceDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;");

        return new InsuranceDbContext(optionsBuilder.Options);
    }
}