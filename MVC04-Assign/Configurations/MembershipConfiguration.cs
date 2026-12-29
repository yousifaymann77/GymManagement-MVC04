using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC02_Assign.Entities;

namespace MVC02_Assign.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(ms => ms.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasOne(ms => ms.Plan)
                   .WithMany(P => P.Memberships)
                   .HasForeignKey(ms => ms.PlanId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
