using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Management_System.Configurations
{
    public class MembershipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(ms => ms.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(ms=>ms.Plan)
                .WithMany(p=>p.PlanSubscriptions)
                .HasForeignKey(ms=>ms.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.Member)
                .WithMany(m => m.MemberSubscriptions)
                .HasForeignKey(ms => ms.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
    
}
