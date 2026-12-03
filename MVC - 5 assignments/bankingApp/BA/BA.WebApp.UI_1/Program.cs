
using BA.Application;
using BA.DAL;
using BA.Repository;
using Microsoft.EntityFrameworkCore;

namespace BA.WebApp.UI_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Database Registration
            builder.Services.AddDbContext<BankDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("BADbConStr")));

            // Common Repository Registration
            builder.Services.AddRepositoryRegistrations();

            // Application Services Registration
            builder.Services.AddServiceRegistrations();

            // MVC Registration
            builder.Services.AddControllersWithViews();

            // Build the application AFTER all registrations
            var app = builder.Build();

            // Configure HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
