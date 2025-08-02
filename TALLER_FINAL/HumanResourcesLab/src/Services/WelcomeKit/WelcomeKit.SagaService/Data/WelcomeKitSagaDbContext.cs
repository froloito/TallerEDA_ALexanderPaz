using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace WelcomeKit.SagaService.Data
{
    public class WelcomeKitSagaDbContext : SagaDbContext
    {
        public WelcomeKitSagaDbContext(DbContextOptions<WelcomeKitSagaDbContext> options)
            : base(options)
        {
        }

        public DbSet<WelcomeKitSagaState> WelcomeKitSagas { get; set; } = null!;

        protected override IEnumerable<ISagaClassMap> Configurations
        {
            get
            {
                yield return new WelcomeKitSagaStateMap();
            }
        }
    }
}
