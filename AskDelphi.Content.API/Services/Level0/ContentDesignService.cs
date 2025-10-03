using AskDelphi.Content.API.Data;
using AskDelphi.Content.API.Exceptions;
using AskDelphiEditingAPI.DTO;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AskDelphi.Content.API.Services.Level0;

public class ContentDesignService(ILogger<ContentDesignService> logger, IMemoryCache memoryCache) : IContentDesignService
{
    private static System.Text.Json.JsonSerializerOptions CamelCaseNamingPolicy = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };
    public async Task<ContentDesign> FetchContentDesign(AskDelphiContentAPIContext context)
    {
        return await memoryCache.GetOrCreateAsync($"ConbtentDesign-{context.TenantId}-{context.ProjectId}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return await FetchContentDesignUncached(context);
        }) ?? throw new InvalidOperationException("Could not load content design");
    }

    public async Task<ContentDesign> FetchContentDesignUncached(AskDelphiContentAPIContext context)
    {
        logger.LogInformation("Fetching content design for project {Project} on tenant {Tenant}", context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v1/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/contentdesign";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            response = await httpClient.GetAsync(requestUri).ConfigureAwait(false);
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
            APIResponse<ContentDesign> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<ContentDesign>>(json, CamelCaseNamingPolicy)
                ?? throw new InvalidOperationException("Failed to deserialize response.");
            if (!apiResponse.Success)
            {
                throw new AskDelphiAPIFailedException("API reported failure", new ErrorDetail { Code = apiResponse.ErrorCode, Message = apiResponse.ErrorMessage });
            }
            return (apiResponse?.Response ?? null) ?? throw new InvalidOperationException("Content design is not set.");
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from API key service.", ex);
        }
    }
}
