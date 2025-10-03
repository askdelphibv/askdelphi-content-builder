using AskDelphiEditingAPI.DTO;
using AskDelphiEditingAPI.DTO.Topic.Models;
using AskDelphiEditingAPI.DTO.Topic.Requests;
using AskDelphiEditingAPI.DTO.WorkflowDTOs.Responses;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace AskDelphi.Content.API.Services.Level0;

public class WorkflowService(ILogger<WorkflowService> logger) : IWorkflowService
{
    private static System.Text.Json.JsonSerializerOptions CamelCaseNamingPolicy = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    /// <inheritdoc/>
    public async Task<Guid> GetDefaultEditingStageID(AskDelphiContentAPIContext context)
    {
        PostSearchWorkflowsResponse workflows = await GetWorkflows(context);
        AskDelphiEditingAPI.DTO.WorkflowDTOs.Models.ResponseWorkflowSearchResult defaultWorkflow = workflows.Data.First();
        GetWorkflowByIdResponse workflow = await GetWorkflowById(context, defaultWorkflow.Id);
        AskDelphiEditingAPI.DTO.WorkflowDTOs.Models.ResponseWorkflowStageModel? defaultStage = workflow.Data.Stages.First(s => s.IsDefault);
        return defaultStage.Id;
    }

    /// <inheritdoc/>
    public async Task<Guid> CheckOutDefaultEditingStageForTopic(AskDelphiContentAPIContext context, Guid topicGuid)
    {
        logger.LogInformation("Checking out default editing stage for topic {Topic} in project {Project} on tenant {Tenant}", topicGuid, context.ProjectId, context.TenantId);

        string requestUri = $"{context.ApiServer}v3/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic/{topicGuid}/workflowstate";
        PostTopicWorkflowStateV3Request body = new()
        {
            // Not specifying version means the default stage gets checked out
            Action = TopicWorkflowStateActionEnum.CheckOut
        };

        using HttpClient httpClient = new();
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));
            response = await httpClient.PostAsJsonAsync(requestUri, body).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to connect to {requestUri}.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"{requestUri} endpoint returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            APIResponse<PostTopicWorkflowReponse> responseValue = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PostTopicWorkflowReponse>>(json, CamelCaseNamingPolicy) ?? throw new InvalidOperationException($"Failed to deserialize response for {requestUri}.");
            if (!responseValue.Success)
            {
                throw new InvalidOperationException($"Failed on {requestUri}");
            }
            return responseValue.Response?.TopicVersionId ?? throw new InvalidOperationException($"The topic with ID {topicGuid} could not be checked out. There is no version ID in the response.");
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from token endpoint.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task CheckInAsDefaultEditingStage(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid)
    {
        logger.LogInformation("Checking in topic {Topic} version {Version} as default editing stage in project {Project} on tenant {Tenant}", topicGuid, topicVersionGuid, context.ProjectId, context.TenantId);

        Guid defaultEditingStage = await GetDefaultEditingStageID(context);

        string requestUri = $"{context.ApiServer}v4/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topic/{topicGuid}/topicVersion/{topicVersionGuid}/workflowstate";

        RequestTopicWorkflowActionModel actionRequestModel = new()
        {
            ApplyWorkflowStageIds = [defaultEditingStage],
            ApplyWorkflowTransitionIds = [],
            IncreaseMajorVersionNo = false
        };

        PostTopicWorkflowStateV4Request body = new()
        {
            Action = TopicWorkflowStateActionEnum.CheckIn,
            WorkflowActions = actionRequestModel,
            IsExternal = false
        };

        using HttpClient httpClient = new();
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));
            response = await httpClient.PostAsJsonAsync(requestUri, body).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to connect to {requestUri}.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"{requestUri} endpoint returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            APIResponse<PostTopicWorkflowReponse> responseValue = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PostTopicWorkflowReponse>>(json, CamelCaseNamingPolicy) ?? throw new InvalidOperationException($"Failed to deserialize response for {requestUri}.");
            if (!responseValue.Success)
            {
                throw new InvalidOperationException($"Failed on {requestUri}");
            }
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from token endpoint.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<PostSearchWorkflowsResponse> GetWorkflows(AskDelphiContentAPIContext context)
    {
        logger.LogInformation("Retrieving workflows for project {Project} on tenant {Tenant}", context.ProjectId, context.TenantId);

        string requestUri = $"{context.ApiServer}v1/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/workflow/search";
        using HttpClient httpClient = new();
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));
            response = await httpClient.PostAsync(requestUri, null).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to connect to {requestUri}.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"{requestUri} endpoint returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            APIResponse<PostSearchWorkflowsResponse> responseValue = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PostSearchWorkflowsResponse>>(json, CamelCaseNamingPolicy) ?? throw new InvalidOperationException($"Failed to deserialize response for {requestUri}.");
            if (!responseValue.Success)
            {
                throw new InvalidOperationException($"Failed on {requestUri}");
            }

            return responseValue.Response ?? throw new InvalidOperationException($"Failed on {requestUri}");
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from token endpoint.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<GetWorkflowByIdResponse> GetWorkflowById(AskDelphiContentAPIContext context, Guid workflowId)
    {
        logger.LogInformation("Retrieving workflow {Workflow} for project {Project} on tenant {Tenant}", workflowId, context.ProjectId, context.TenantId);

        string requestUri = $"{context.ApiServer}v1/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/workflow/{workflowId}";
        using HttpClient httpClient = new();
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));
            response = await httpClient.GetAsync(requestUri).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to connect to {requestUri}.", ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"{requestUri} endpoint returned error {(int)response.StatusCode}: {response.ReasonPhrase}");
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        try
        {
            APIResponse<GetWorkflowByIdResponse> responseValue = System.Text.Json.JsonSerializer.Deserialize<APIResponse<GetWorkflowByIdResponse>>(json,
                CamelCaseNamingPolicy) ?? throw new InvalidOperationException($"Failed to deserialize response for {requestUri}.");
            if (!responseValue.Success)
            {
                throw new InvalidOperationException($"Failed on {requestUri}");
            }

            return responseValue.Response ?? throw new InvalidOperationException($"Failed on {requestUri}");
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from token endpoint.", ex);
        }
    }
}
