using System;
using System.Net.Http;
using System.Threading.Tasks;
using Jose;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace DescopeSampleApp.Services
{
    /// <summary>
    /// Validates Descope JWT session tokens using JWKS public keys.
    ///
    /// Registration:
    ///   Use the AddDescopeAuthentication extension method in AuthenticationExtensions.cs
    ///   to register this service and its dependencies in the DI container.
    ///
    ///   Example (in Program.cs):
    ///     builder.Services.AddDescopeAuthentication(builder.Configuration);
    /// </summary>
    public class TokenValidator
    {
        private readonly HttpClient _httpClient;
        private readonly string _projectId;
        private readonly ILogger<TokenValidator> _logger;

        public TokenValidator(
            HttpClient httpClient,
            IOptions<DescopeOptions> options,
            ILogger<TokenValidator> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _projectId = options?.Value?.ProjectId
                ?? throw new ArgumentNullException(nameof(options), "DescopeOptions.ProjectId must be configured.");
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<string> ValidateSession(string sessionToken)
        {
            try
            {
                var jwks = await GetPublicKeyAsync(_projectId);

                foreach (var jwk in jwks.Keys)
                {
                    try
                    {
                        Jwk pubKey = jwk;
                        var payload = JWT.Decode(sessionToken, jwk);
                        return payload;
                    }
                    catch (Exception)
                    {
                        // If decoding fails with this key, try the next one
                    }
                }

                throw new Exception("Failed to validate token with any JWK.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing and verifying token: {Message}", ex.Message);
                throw;
            }
        }

        public bool VerifyTokenExpiration(string sessionToken)
        {
            try
            {
                var payload = JWT.Payload<JObject>(sessionToken);
                var expirationTime = DateTimeOffset.FromUnixTimeSeconds((long)payload["exp"]);
                return expirationTime > DateTimeOffset.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying token expiration: {Message}", ex.Message);
                return false;
            }
        }

        private async Task<JwkSet> GetPublicKeyAsync(string projectId)
        {
            try
            {
                var url = $"https://api.descope.com/{projectId}/.well-known/jwks.json";
                string keys = await _httpClient.GetStringAsync(url);
                JwkSet jwks = JwkSet.FromJson(keys, JWT.DefaultSettings.JsonMapper);
                return jwks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching public key: {Message}", ex.Message);
                throw;
            }
        }
    }
}
