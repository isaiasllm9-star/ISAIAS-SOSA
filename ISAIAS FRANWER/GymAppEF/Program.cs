using Microsoft.Extensions.DependencyInjection;
using GymAppEF.Database;
using GymAppEF.Repository;
using GymAppEF.Services;
using GymAppEF.Screens;

namespace GymAppEF
{
    class Program
    {
        static void Main(string[] args)
        {
            var services = new ServiceCollection();

            // DbContext Configuration
            services.AddDbContext<GymDbContext>();

            // Dependency Injection (Constructor Injection)
            services.AddScoped<IMiembroRepository, MiembroRepository>();
            services.AddScoped<IMiembroService, MiembroService>();
            services.AddScoped<MainScreen>();

            var serviceProvider = services.BuildServiceProvider();

            // Ensure DB is created
            using (var scope = serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                db.Database.EnsureCreated();
            }

            var mainScreen = serviceProvider.GetRequiredService<MainScreen>();
            mainScreen.ShowMenu();
        }
    }
}
