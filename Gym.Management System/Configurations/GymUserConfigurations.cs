using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Management_System.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("nvarchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("nvarchar")
                .HasMaxLength(100);

            builder.Property(x => x.Phone)
               .HasColumnType("nvarchar")
               .HasMaxLength(11);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ComplexProperty(x => x.Address);

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("EmailCheck", "Email Like '_%@_%.-%'");
                x.HasCheckConstraint("PhoneCheck", "LEN(Phone) = 11 AND Phone Like '01[0125]%'");
            });

        }
    }
}
