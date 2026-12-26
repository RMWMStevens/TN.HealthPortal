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

        // Makes or updates the database, and fills it with SampleData.sql when it has no vet.
        public static void PrepareDemoDatabase(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.Migrate();
            if (!context.Set<Veterinarian>().Any())
            {
                context.Database.ExecuteSqlRaw(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "SampleData.sql")));
            }
        }
    }
}