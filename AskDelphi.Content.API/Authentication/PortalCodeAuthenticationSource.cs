using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AskDelphi.Content.API.Authentication;

/// <summary>
/// Will connect to the portal to exchange the authentication code for a token pair when the code is first used, will afterwards
/// use the persisted token and refresh that as neded.
/// </summary>
/// <param name="logger"></param>
/// <param name="persistenceHelper"></param>
/// <param name="memoryCache"></param>
public class PortalCodeAuthenticationSource(ILogger<PortalCodeAuthenticationSource> logger, IPersistenceHelper persistenceHelper, IMemoryCache memoryCache) : IAuthenticationSource
{
    internal record AccessTokenData(string PortalCode, string JwtToken, string RefreshToken, string Url, DateTimeOffset Expires);
    internal record RegistrationModel(string id, string accessToken, string refreshToken, string url);
    internal record RefreshResponse(string token, string refresh);

    const string PersistenceKey = "PortalCodeAuthenticationSource.ImolaToken";

    public string Name => $"Authenticate using a portal code";

    private AccessTokenData? imolaToken = null;

    /// <summary>
    /// Prime this module with the basic authentication data. Will immediately fetch the token pair if not already persisted.
    /// </summary>
    /// <param name="apiServer"></param>
    /// <param name="portalServer"></param>
    /// <param name="portalCode"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task Authenticate(string apiServer, string portalServer, string portalCode)
    {
        string? token = await persistenceHelper.GetText($"{PersistenceKey}.{portalCode}");
        if (token == null)
        {
            // Obtain the token using the portal code (use once)
            await GetTokensUsingPortalCode(apiServer, portalServer, portalCode);
            await persistenceHelper.StoreText($"{PersistenceKey}.{portalCode}", System.Text.Json.JsonSerializer.Serialize(imolaToken));
        }
        else
        {
            imolaToken = System.Text.Json.JsonSerializer.Deserialize<AccessTokenData>(token) ?? throw new InvalidOperationException($"Failed to deserialize token pair, consider clearing persistent cache for '{portalCode}'.");            
        }
    }

    private SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    /// <inheritdoc/>
    /// <remarks>
    /// Authentication is a two-step process. First a publication token is obtained from the publication service,
    /// via a portal code. This token is then used to obtain a special editing API token from the publication 
    /// service which is a different token.
    /// 
    /// Only the publication can be refreshed, so for editing API tokens, we will cache them in memory until they
    /// expire and then request a new one. If the publication token to fetch this with has expired, it's refreshed
    /// first.
    /// </remarks>
    public async Task<string> GetToken(AskDelphiContentAPIContext context)
    {
        // Serialize access to GetToken to avoid multiple simultaneous refreshes.
        await semaphore.WaitAsync();
        try
        {
            // The token that we keep is the publication server token; this can be refreshed.
            // Using an endpoint on the publication service, this can be converted into an editing API token.
            // That should be done prior to using the token; we will not persist that token though.
            if (imolaToken == null)
            {
                throw new InvalidOperationException($"Not authenticated, call {nameof(Authenticate)} first.");
            }

            // If the imola token is almost expired, refresh that first; even if the API token is still valid.
            if (imolaToken.Expires - DateTimeOffset.UtcNow < TimeSpan.FromMinutes(5))
            {
                logger.LogInformation("Token will expire {Expires}: Refreshing the token.", imolaToken.Expires);
                // Refresh the token
                await RefreshToken();
            }

            // Having an Imola token, convert it into an editing API token.
            return await GetEditingAPITokenFor(context);
        }
        finally
        {
            semaphore.Release();
        }
    }

    private async Task<string> GetEditingAPITokenFor(AskDelphiContentAPIContext context)
    {
        // The editing API token is short-lived and cannot be refreshed, so we will cache it in memory until it expires.
        string cacheKey = $"editing-api-token-for-{imolaToken?.PortalCode ?? throw new InvalidOperationException("Portal code not included in current token")}";
        string? token = memoryCache.Get<string>(cacheKey);
        if (token != null)
        {
            return token;
        }

        // If the token was not in the cache, fetch a fresh one from <publication-uri>/api/token/EditingApiToken
        logger.LogInformation("Obtaining new editing API token for Imola token.");

        using var httpClient = new HttpClient();
        Uri uri = new Uri(imolaToken?.Url ?? throw new InvalidOperationException("No URL in token data."));
        string requestUri = $"{uri.Scheme}://{uri.Host}/api/token/EditingApiToken";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", imolaToken.JwtToken);
            response = await httpClient.GetAsync(requestUri).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Failed to connect to the publication server's token endpoint.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Publication server's token endpoint returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            string editingApiToken = System.Text.Json.JsonSerializer.Deserialize<string>(json)
                ?? throw new InvalidOperationException("Failed to deserialize EditingApiToken response.");
            DateTimeOffset expires = GetJwtExpirationUtc(editingApiToken);

            logger.LogInformation("Obtained new editing API token for Imola token. New expiration time is {Expires}.", expires);

            memoryCache.Set(cacheKey, editingApiToken, expires - TimeSpan.FromMinutes(1));

            return editingApiToken;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from token endpoint.", ex);
        }
    }

    private async Task GetTokensUsingPortalCode(string apiServer, string portalServer, string portalCode)
    {
        RegistrationModel model = await GetRegistrationModelAsync(portalServer, portalCode);
        DateTimeOffset exp = GetJwtExpirationUtc(model.accessToken);
        imolaToken = new AccessTokenData(portalCode, model.accessToken, model.refreshToken, model.url, exp);
    }

    private async Task RefreshToken()
    {
        using var httpClient = new HttpClient();
        Uri uri = new Uri(imolaToken?.Url ?? throw new InvalidOperationException("No URL in token data."));
        string requestUri = $"{uri.Scheme}://{uri.Host}/api/token/refresh" +
            $"?token={Uri.EscapeDataString(imolaToken.JwtToken)}" +
            $"&refreshToken={Uri.EscapeDataString(imolaToken.RefreshToken)}"
            ;
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", imolaToken.JwtToken);
            response = await httpClient.GetAsync(requestUri).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Failed to connect to the publication server's refresh endpoint.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Publication server's refresh endpoint returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            var refreshResult = System.Text.Json.JsonSerializer.Deserialize<RefreshResponse>(json)
                ?? throw new InvalidOperationException("Failed to deserialize refresh response.");

            imolaToken = new AccessTokenData(
                imolaToken.PortalCode,
                refreshResult?.token ?? throw new InvalidOperationException("No token in refresh response."),
                refreshResult?.refresh ?? throw new InvalidOperationException("No refresh token in refresh response."),
                imolaToken.Url,
                GetJwtExpirationUtc(refreshResult.token)
                );

            await persistenceHelper.StoreText($"{PersistenceKey}.{imolaToken.PortalCode}", System.Text.Json.JsonSerializer.Serialize(imolaToken));
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from refresh service.", ex);
        }
    }

    private async Task<RegistrationModel> GetRegistrationModelAsync(string portalServer, string portalCode)
    {
        using var httpClient = new HttpClient();
        var requestUri = $"{portalServer}/api/session/registration?sessionCode={Uri.EscapeDataString(portalCode)}";

        HttpResponseMessage response;
        try
        {
            response = await httpClient.GetAsync(requestUri).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Failed to connect to the portal server.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Portal server returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            var registration = System.Text.Json.JsonSerializer.Deserialize<RegistrationModel>(json)
                ?? throw new InvalidOperationException("Failed to deserialize registration response.");
            return registration;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from portal server.", ex);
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