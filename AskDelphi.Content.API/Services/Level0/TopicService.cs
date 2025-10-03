using AskDelphi.Content.API.Data;
using AskDelphi.Content.API.Exceptions;
using AskDelphiEditingAPI.DTO;
using AskDelphiEditingAPI.DTO.Editors;
using AskDelphiEditingAPI.DTO.Shared;
using AskDelphiEditingAPI.DTO.Topic.Requests;
using AskDelphiEditingAPI.DTO.Topic.Responses;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using static AskDelphiEditingAPI.DTO.GetContentDesignResponse;

namespace AskDelphi.Content.API.Services.Level0;

public class TopicService(ILogger<TopicService> logger) : ITopicService
{
    private static System.Text.Json.JsonSerializerOptions CamelCaseNamingPolicy = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    public async Task AddRelation(AskDelphiContentAPIContext context, TopicVersionIdentifier sourceTopicId, TopicVersionIdentifier targetTopicId, TopicTypeRelation relationType)
    {
        if (null == relationType) throw new ArgumentNullException(nameof(relationType));

        logger.LogInformation("Adding relation of type {RelationType} from topic {FromTopic} to topic {ToTopic} for project {Project} on tenant {Tenant}", relationType.PyramidLevelTitle, sourceTopicId.TopicGuid, targetTopicId.TopicGuid, context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v2/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic/{sourceTopicId.TopicGuid}/topicVersion/{sourceTopicId.TopicVersionGuid}/relation";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            PostTopicAddRelationRequest request = new()
            {
                RelationTypeId = relationType.Key,
                SourceTopicId = sourceTopicId.TopicGuid,
                TargetTopicIds = [ targetTopicId.TopicGuid ]
            };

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

    public async Task AddTag(AskDelphiContentAPIContext context, TopicVersionIdentifier sourceTopicId, TopicVersionIdentifier hierarchyTopicData, Guid nodeId)
    {
        if (null == hierarchyTopicData) throw new ArgumentNullException(nameof(hierarchyTopicData));

        logger.LogInformation("Tagging topic {Topic} with hierarchy {Hierarchy} for project {Project} on tenant {Tenant}", sourceTopicId.TopicGuid, hierarchyTopicData.TopicGuid, context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v2/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic/{sourceTopicId.TopicGuid}/topicVersion/{sourceTopicId.TopicVersionGuid}/tag";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            PostTopicTagRequest request = new()
            {
                Tags = [ new ResponseTagModel
                {
                    HierarchyTopicId = hierarchyTopicData.TopicGuid,
                    HierarchyNodeId = nodeId,                    
                } ]
            };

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
            APIResponse<PostTopicTagResponse> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PostTopicTagResponse>>(json, CamelCaseNamingPolicy)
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

    public async Task<TopicVersionIdentifier> CreateTopic(AskDelphiContentAPIContext context, string topicTitle, Guid topicTypeId)
    {
        logger.LogInformation("Creating a topic with name {Title} and type {Type} for project {Project} on tenant {Tenant}", topicTitle, topicTypeId, context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v4/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            PostTopicNewRequestV4 request = new()
            {
                CopyParentTags = false,
                TopicId = Guid.NewGuid(),
                TopicTitle = topicTitle,
                TopicTypeId = topicTypeId,
            };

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
            APIResponse<PostTopicNewResponse> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PostTopicNewResponse>>(json, CamelCaseNamingPolicy)
                ?? throw new InvalidOperationException("Failed to deserialize response.");
            if (!apiResponse.Success)
            {
                throw new AskDelphiAPIFailedException("API reported failure", new ErrorDetail { Code = apiResponse.ErrorCode, Message = apiResponse.ErrorMessage });
            }
            return new TopicVersionIdentifier
            {
                TopicGuid = apiResponse.Response?.TopicId ?? throw new InvalidOperationException("API did not return topic ID"),
                TopicVersionGuid = apiResponse.Response?.TopicVersionKey ?? throw new InvalidOperationException("API did not return topic version ID"),
                TopicTitle = topicTitle,
                TopicTypeGuid = topicTypeId
            };
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from API key service.", ex);
        }
    }

    public async Task<GetTopicContentPartsResponse> GetTopicParts(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid)
    {
        logger.LogInformation("Reading a topic with name {TopicGuid} for project {Project} on tenant {Tenant}", topicGuid, context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v3/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic/{topicGuid}/topicVersion/{topicVersionGuid}/part";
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
            APIResponse<GetTopicContentPartsResponse> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<GetTopicContentPartsResponse>>(json, CamelCaseNamingPolicy)
                ?? throw new InvalidOperationException("Failed to deserialize response.");
            if (!apiResponse.Success)
            {
                throw new AskDelphiAPIFailedException("API reported failure", new ErrorDetail { Code = apiResponse.ErrorCode, Message = apiResponse.ErrorMessage });
            }
            return apiResponse.Response;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received.", ex);
        }
    }

    public async Task UpdateTopicMetadata(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid, AskDelphiEditingAPI.DTO.Shared.KeyValuePair[] keyValuePairs)
    {
        logger.LogInformation("Updating metadata for the topic {TopicGuid} for project {Project} on tenant {Tenant}", topicGuid, context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v2/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic/{topicGuid}/topicVersion/{topicVersionGuid}/topicversionmetadata";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            PutUpdateTopicVersionMetadataRequest request = new()
            {
                Data = keyValuePairs ?? []
            };

            response = await httpClient.PutAsJsonAsync(requestUri, request).ConfigureAwait(false);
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
            APIResponse<PutUpdateTopicVersionMetadataResponse> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PutUpdateTopicVersionMetadataResponse>>(json, CamelCaseNamingPolicy)
                ?? throw new InvalidOperationException("Failed to deserialize response.");
            if (!apiResponse.Success)
            {
                throw new AskDelphiAPIFailedException("API reported failure", new ErrorDetail { Code = apiResponse.ErrorCode, Message = apiResponse.ErrorMessage });
            }
            ;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from API key service.", ex);
        }
    }

    public async Task UpdateTopicPart(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid, TopicPart part)
    {
        logger.LogInformation("Updating a the topic {TopicGuid} for project {Project} on tenant {Tenant} for part {Part}", topicGuid, context.ProjectId, context.TenantId, part.PartId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v2/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic/{topicGuid}/topicVersion/{topicVersionGuid}/part/{part.PartId}";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            PutContentTopicPartRequest request = new()
            {
                Part = part
            };

            response = await httpClient.PutAsJsonAsync(requestUri, request).ConfigureAwait(false);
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
            APIResponse<PutContentTopicPartResponse> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PutContentTopicPartResponse>>(json, CamelCaseNamingPolicy)
                ?? throw new InvalidOperationException("Failed to deserialize response.");
            if (!apiResponse.Success)
            {
                throw new AskDelphiAPIFailedException("API reported failure", new ErrorDetail { Code = apiResponse.ErrorCode, Message = apiResponse.ErrorMessage });
            };
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from API key service.", ex);
        }
    }
}
