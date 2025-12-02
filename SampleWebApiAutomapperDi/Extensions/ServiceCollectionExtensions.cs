using Microsoft.EntityFrameworkCore;
using SampleWebApiAutomapperDi.Data;
using SampleWebApiAutomapperDi.Mapping;
using SampleWebApiAutomapperDi.Repositories;
using SampleWebApiAutomapperDi.Services;

namespace SampleWebApiAutomapperDi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, string connectionString)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
               options.UseSqlServer(connectionString));

            // AutoMapper
            services.AddAutoMapper(typeof(MappingProfile));


            // Repositories
            services.AddScoped<IProductRepository, ProductRepository>();


            services.AddScoped<IProductService, ProductService>();
      


            return services;

        }

    }
}
