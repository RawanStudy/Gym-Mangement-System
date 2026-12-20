using Gym__Mangement_System.Context;
using Gym__Mangement_System.Repositories.Classes;
using Gym__Mangement_System.Repositories.Interfaces;
using Gym__Mangement_System.Services.Classes;
using Gym__Mangement_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym__Mangement_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //DI
            
            builder.Services.AddScoped<IPlanRepository, PlanRepositroy>();
            //builder .Services.AddKeyedScoped<IPlanRepository, PlanRepositroy>("Repo");
           
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
            builder.Services.AddScoped<IPlanServace, PlanServace>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberServace, MemberServace>();
            builder.Services.AddDbContext<GymDbContext>(o =>
            {
                o.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
            });

            var app = builder.Build();  

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
