using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace AskDelphi.Content.API.Authentication;

public class ApiKeyAuthenticationSource(ILogger<ApiKeyAuthenticationSource> logger, IMemoryCache memoryCache) : IAuthenticationSource
{
    internal record ClaimTuple(string type, string value);
    internal record TokenApiData(string token, string? refresh);
    internal record TokenApiResponse(bool success, string errorCode, string errorMessage, TokenApiData response);

    public string Name => $"Authenticate using an API key";

    private string apiServer = string.Empty;
    private string apiKey = string.Empty;
    private Dictionary<string, string> claims = [];

    /// <summary>
    /// Prime the authentication module with the basic authentication data.
    /// </summary>
    /// <param name="apiServer"></param>
    /// <param name="apiKey"></param>
    /// <param name="claims">Must not be null.</param>
    /// <returns></returns>
    public async Task Authenticate(string apiServer, string apiKey, Dictionary<string,string> claims)
    {
        this.apiServer = apiServer ?? throw new ArgumentNullException(nameof(apiServer));
        this.apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        this.claims = claims ?? throw new ArgumentNullException(nameof(claims));

        await Task.CompletedTask;
    }

    private SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    /// <inheritdoc/>
    public async Task<string> GetToken(AskDelphiContentAPIContext context)
    {
        // Prevent multiple simultaneous requests from causing multiple token fetches.
        await semaphore.WaitAsync();
        try
        {
            return await GetEditingAPITokenFor(context);
        }
        finally
        {
            semaphore.Release();
        }
    }

    private async Task<string> GetEditingAPITokenFor(AskDelphiContentAPIContext context)
    {
        string cacheKey = $"editing-api-token-for-{apiKey}";
        string? token = memoryCache.Get<string>(cacheKey);
        if (token != null)
        {
            return token;
        }

        logger.LogInformation("Obtaining new editing API token for API token.");

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v1/auth/key";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", $"{apiKey}");
            ClaimTuple[] tuples = claims.Select(c => new ClaimTuple(c.Key, c.Value))
                .Concat([
                    new ClaimTuple("https://tempuri.org/askdelphi/editor2/tenant", context.TenantId.ToString()),
                    ]).ToArray();

            response = await httpClient.PostAsJsonAsync(requestUri, tuples).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Failed to connect to the api server's endpoint.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Api server's endpoint returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            TokenApiResponse apiResponse = System.Text.Json.JsonSerializer.Deserialize<TokenApiResponse>(json)
                ?? throw new InvalidOperationException("Failed to deserialize token response.");
            DateTimeOffset expires = GetJwtExpirationUtc(apiResponse.response.token);

            logger.LogInformation("Obtained new editing API token for API token. New expiration time is {Expires}.", expires);

            memoryCache.Set(cacheKey, apiResponse.response.token, expires - TimeSpan.FromMinutes(1));

            return apiResponse.response.token;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from API key service.", ex);
        }
    }

    private static DateTimeOffset GetJwtExpirationUtc(string jwtToken)
    {
        // JWT format: header.payload.signature
        var parts = jwtToken.Split('.');
        if (parts.Length != 3)
            throw new ArgumentException("Invalid JWT token format.");

        string payload = parts[1];
        // Pad base64 string if needed
        int pad = 4 - (payload.Length % 4);
        if (pad < 4) payload += new string('=', pad);

        var jsonBytes = Convert.FromBase64String(payload.Replace('-', '+').Replace('_', '/'));
        var json = System.Text.Encoding.UTF8.GetString(jsonBytes);

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("exp", out var expElement))
            throw new InvalidOperationException("JWT does not contain 'exp' claim.");

        long expSeconds = expElement.GetInt64();
        return DateTimeOffset.FromUnixTimeSeconds(expSeconds).ToUniversalTime();
    }
}
