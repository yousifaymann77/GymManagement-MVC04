using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC02_Assign.Entities;

namespace MVC02_Assign.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_Capacity", "Capacity BETWEEN 1 AND 25");
                TB.HasCheckConstraint("CK_EndDate", "EndDate > StartDate");
            });
        }
    }
}
