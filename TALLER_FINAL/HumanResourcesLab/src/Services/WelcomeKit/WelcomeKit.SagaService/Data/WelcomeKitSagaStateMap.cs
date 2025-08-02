using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WelcomeKit.SagaService.Data
{
    public class WelcomeKitSagaStateMap : SagaClassMap<WelcomeKitSagaState>
    {
        protected override void Configure(EntityTypeBuilder<WelcomeKitSagaState> entity, ModelBuilder model)
        {
            entity.Property(x => x.CurrentState).HasMaxLength(64);
            entity.Property(x => x.RowVersion).IsRowVersion();

            entity.HasKey(x => x.CorrelationId);

            entity.ToTable("WelcomeKitSagaStates");
        }
    }
}
