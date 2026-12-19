using Gym__Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym__Mangement_System.Configurations;

public class TrainerConfiguration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
{
    public new void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.Property(x => x.CreateAt).HasColumnName("HireDate").HasDefaultValueSql("GETDATE()");
        base.Configure(builder);
    }
}