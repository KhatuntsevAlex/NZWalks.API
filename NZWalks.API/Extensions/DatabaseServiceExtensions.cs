using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;

namespace NZWalks.API.Extensions
{
    public static class DatabaseServiceExtensions
    {
        public static IServiceCollection AddDatabaseContexts(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<NZWalksDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("NZWalksConnectionString")));

            services.AddDbContext<NZWalksAuthDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("NZWalksAuthConnectionString")));

            return services;
        }
    }
}