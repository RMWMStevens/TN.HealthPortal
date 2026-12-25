using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TN.HealthPortal.Data.EF.Repositories;
using TN.HealthPortal.Logic.Entities;
using TN.HealthPortal.Logic.Repositories;

namespace TN.HealthPortal.Data.EF
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                        configuration.GetConnectionString("DatabaseConnectionString"),
                        builder => builder.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<IDewormingSchemeRepository, DewormingSchemeRepository>();
            services.AddScoped<IFarmRepository, FarmRepository>();
            services.AddScoped<IPathogenRepository, PathogenRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IRegionRepository, RegionRepository>();
            services.AddScoped<IVaccinationSchemeRepository, VaccinationSchemeRepository>();
            services.AddScoped<IVeterinarianRepository, VeterinarianRepository>();
            services.AddScoped<IManufacturerRepository, ManufacturerRepository>();

            return services;
        }

        // Makes the database when there is none, and fills an empty one with SampleData.sql.
        public static void PrepareDemoDatabase(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            database.Database.Migrate();
            if (!database.Set<Veterinarian>().Any())
            {
                database.Database.ExecuteSqlRaw(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "SampleData.sql")));
            }
        }
    }
}