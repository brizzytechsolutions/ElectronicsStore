using Microsoft.AspNetCore.Authentication;

namespace ElectronicsStore.Api.Authentication;

public static class ApiKeyAuthExtensions
{
    public static IServiceCollection AddApiKeyAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection("ApiKey");
        var apiKey = section["Key"]
            ?? throw new InvalidOperationException("ApiKey:Key is not configured.");

        services.AddAuthentication(ApiKeyAuthenticationOptions.SchemeName)
            .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
                ApiKeyAuthenticationOptions.SchemeName,
                options =>
                {
                    options.HeaderName = section["HeaderName"] ?? ApiKeyAuthenticationOptions.DefaultHeaderName;
                    options.ApiKey = apiKey;
                });

        services.AddAuthorization();
        return services;
    }
}
