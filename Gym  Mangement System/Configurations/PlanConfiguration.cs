using Gym__Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym__Mangement_System.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreateAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(x => {
                x.HasCheckConstraint("CK_DurationDaysConstraint", "DurationDays Between 1 and 365");
            });
        }
    }
}
