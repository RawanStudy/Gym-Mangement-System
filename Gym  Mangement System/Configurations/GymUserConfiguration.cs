using Gym__Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym__Mangement_System.Configurations
{
    public class GymUserConfiguration<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(50).HasColumnType("Varchar");
            builder.Property(x => x.Email).HasColumnType("Varchar(100)");
            builder.Property(x => x.Phone).HasColumnType("Varchar(11)");
            builder.ComplexProperty(x => x.address);// builder.OwnsOne(x => x.address);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_EmailConstraint", " Email Like '_%@_%._%' ");
                x.HasCheckConstraint("Ck_PhoneConstraint", " Len(Phone)=11 And Phone Like '011%' or Phone Like '010%' or Phone Like '012%' or Phone Like '015%' ");
            });
            
        }
    }
}
