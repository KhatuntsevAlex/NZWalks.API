using NZWalks.API.Repositories;

namespace NZWalks.API.Extensions
{
    public static class RepositoryServiceExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IRegionRepository, SQLRegionRepository>();
            services.AddScoped<IWalkRepository, SQLWalkRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<IImageRepository, LocalImageRepository>();

            return services;
        }
    }
}