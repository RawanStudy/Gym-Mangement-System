using Gym__Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Data.Common;
using System.Reflection;

namespace Gym__Mangement_System.Context
{
    public class GymDbContext:DbContext
    {
        public GymDbContext (DbContextOptions<GymDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
       

        public DbSet <Member> Members { get; set; }
        public DbSet <Trainer> Trainers { get; set; }
        public DbSet <Plan> Plans { get; set; }
        public DbSet <Session> Sessions { get; set; }
        public DbSet<MemberShip> MembersShip { get; set; }
    }
}
