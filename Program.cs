using Microsoft.EntityFrameworkCore;
using MYGame.Data;

namespace MYGame
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder =
                WebApplication.CreateBuilder(args);

            // =========================
            // DATABASE CONNECTION
            // =========================
            builder.Services.AddDbContext<GameDbContext>(
                options =>
                    options.UseSqlServer(
                        builder.Configuration
                        .GetConnectionString(
                            "DefaultConnection")));

            // =========================
            // MVC
            // =========================
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // =========================
            // ERROR HANDLING
            // =========================
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // =========================
            // MIDDLEWARE
            // =========================
            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // =========================
            // DEFAULT ROUTE
            // =========================
            app.MapControllerRoute(
                name: "default",
                pattern:
                "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}