using Microsoft.AspNetCore.Authentication;

namespace ElectronicsStore.Api.Authentication;

public sealed class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string SchemeName = "ApiKey";
    public const string DefaultHeaderName = "X-Api-Key";

    public string HeaderName { get; set; } = DefaultHeaderName;
    public string ApiKey { get; set; } = string.Empty;
}
