using Microsoft.OpenApi;

namespace NZWalks.API.Extensions
{
    public static class SwaggerServiceExtensions
    {
        public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
        {
            var schemeId = "bearer"; // lowercase per RFC 7235

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "NZ Walks API",
                    Description = "API to manage NZ Walks"
                });

                options.AddSecurityDefinition(schemeId, new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = schemeId,
                    BearerFormat = "JWT",
                    Description = "Enter 'Bearer {token}'"
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement() { [new OpenApiSecuritySchemeReference(schemeId, document)] = [] });
            });

            return services;
        }
    }
}