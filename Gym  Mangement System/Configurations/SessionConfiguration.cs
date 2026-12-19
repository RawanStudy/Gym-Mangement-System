using Gym__Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym__Mangement_System.Configurations;

public class SessionConfiguration:IEntityTypeConfiguration<Session>
{
       public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Session> builder)
   {
       builder.Property(x => x.CreateAt).HasDefaultValueSql("GETDATE()");
       builder.ToTable(x => {
           x.HasCheckConstraint("CK_CapacityConstraint", "Capacity Between 1 and 25");
           x.HasCheckConstraint("CK_StartEndDateConstraint", "EndDate > StartDate");
         
       });
        builder.HasOne(x=>x.Trainer).WithMany(x=>x.sessions).HasForeignKey(x=>x.TrainerId).OnDelete(deleteBehavior:DeleteBehavior.Restrict);
   }

}
