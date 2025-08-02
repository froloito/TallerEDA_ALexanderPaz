using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WelcomeKit.SagaService.Data
{
    public class WelcomeKitSagaDbContextFactory : IDesignTimeDbContextFactory<WelcomeKitSagaDbContext>
    {
        public WelcomeKitSagaDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<WelcomeKitSagaDbContext>();
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=EmpleadosDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;");

            return new WelcomeKitSagaDbContext(optionsBuilder.Options);
        }
    }
}
