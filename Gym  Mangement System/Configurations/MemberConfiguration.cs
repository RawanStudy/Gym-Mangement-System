using Gym__Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym__Mangement_System.Configurations
{
    public class MemberConfiguration :GymUserConfiguration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.CreateAt).HasColumnName("JoinDate").HasDefaultValueSql("GETDATE()");
           base.Configure(builder);
        }
    }
}
