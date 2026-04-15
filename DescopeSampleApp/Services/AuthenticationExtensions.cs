using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DescopeSampleApp.Services
{
    /// <summary>
    /// Extension methods for configuring Descope authentication services.
    /// </summary>
    public static class AuthenticationExtensions
    {
        /// <summary>
        /// Registers Descope authentication services including TokenValidator
        /// and its configuration options.
        ///
        /// Usage in Program.cs:
        ///   builder.Services.AddDescopeAuthentication(builder.Configuration);
        ///
        /// Configuration in appsettings.json:
        ///   {
        ///     "Descope": {
        ///       "ProjectId": "your-project-id"
        ///     }
        ///   }
        /// </summary>
        public static IServiceCollection AddDescopeAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Register DescopeOptions from configuration
            services.Configure<DescopeOptions>(configuration.GetSection("Descope"));

            // Register TokenValidator as a typed HttpClient service.
            // This uses IHttpClientFactory under the hood, providing proper
            // HttpClient lifetime management and avoiding socket exhaustion.
            services.AddHttpClient<TokenValidator>();

            return services;
        }
    }
}
