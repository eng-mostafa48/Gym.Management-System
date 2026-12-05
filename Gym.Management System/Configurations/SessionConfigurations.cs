using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Management_System.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {

            builder.Property(x => x.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CapacityCheck", "Capacity Between 1 And 25");
                t.HasCheckConstraint("EndDate_StartDate_Check", "EndDate > StartDate");
            });

            builder.HasOne(s=>s.Trainer)
                .WithMany(t=>t.Sessions)
                .HasForeignKey(s=>s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
