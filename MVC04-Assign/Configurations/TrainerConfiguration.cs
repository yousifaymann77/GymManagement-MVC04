using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC02_Assign.Entities;

namespace MVC02_Assign.Configurations
{
    public class TrainerConfiguration : GymUserConfiurations<Trainer> , IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            builder.Property(t => t.CreatedAt).HasDefaultValueSql("GETDATE()");
        }
    }
}
