using AskDelphi.Content.API.Data;
using AskDelphi.Content.API.Exceptions;
using AskDelphiEditingAPI.DTO;
using AskDelphiEditingAPI.DTO.HomepageTopicDTO.Requests;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace AskDelphi.Content.API.Services.Level1;

/// <summary>
/// Service calls that are specific to homepage topics.
/// </summary>
public class HomepageService(ILogger<HomepageService> logger) : IHomepageService
{
    private static System.Text.Json.JsonSerializerOptions CamelCaseNamingPolicy = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    public async Task StoreHomepageTabContent(AskDelphiContentAPIContext context, TopicVersionIdentifier createdTopicId, PostStoreHomepageTabContentRequest request)
    {
        logger.LogInformation("Storing homepage tab content for topic {Topic} in project {Project} on tenant {Tenant}", createdTopicId.TopicGuid, context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v1/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/homepage/{createdTopicId.TopicGuid}/tabcontent/store";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            response = await httpClient.PostAsJsonAsync(requestUri, request).ConfigureAwait(false);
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
            APIResponse<PostTopicAddRelationResponse> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PostTopicAddRelationResponse>>(json, CamelCaseNamingPolicy)
                ?? throw new InvalidOperationException("Failed to deserialize response.");
            if (!apiResponse.Success)
            {
                throw new AskDelphiAPIFailedException("API reported failure", new ErrorDetail { Code = apiResponse.ErrorCode, Message = apiResponse.ErrorMessage });
            }
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from API key service.", ex);
        }
    }
}
