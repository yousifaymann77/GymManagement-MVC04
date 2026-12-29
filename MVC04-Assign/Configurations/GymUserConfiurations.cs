using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC02_Assign.Entities;

namespace MVC02_Assign.Configurations
{
    public class GymUserConfiurations<T> : IEntityTypeConfiguration<T> where T :GymUser
    {
        public void Configure (EntityTypeBuilder<T> builder)
        {
            builder.Property(gu => gu.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(gu => gu.Phone).HasColumnType("varchar").HasMaxLength(11);

            builder.HasIndex(gu => gu.Email).IsUnique();
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_Email", "Email LIKE '_%@_%._%'");
                TB.HasCheckConstraint("CK_Phone", "LEN(Phone) = 11 AND Phone Like '01[0125]%'");
            });
            builder.ComplexProperty(gu => gu.Address);
        }

    }
}
