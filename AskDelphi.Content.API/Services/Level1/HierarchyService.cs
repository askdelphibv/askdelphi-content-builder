using AskDelphi.Content.API.Data;
using AskDelphi.Content.API.Exceptions;
using AskDelphiEditingAPI;
using AskDelphiEditingAPI.DTO;
using AskDelphiEditingAPI.DTO.Editors;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace AskDelphi.Content.API.Services.Level1;

public class HierarchyService(ILogger<HierarchyService> logger, IContentDesignService contentDesignService, ITopicService topicService, IWorkflowService workflowService) : IHierarchyService
{
    private static System.Text.Json.JsonSerializerOptions CamelCaseNamingPolicy = new()
    {
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
    };

    public async Task<(TopicVersionIdentifier hierarchy, HierarchyNodeData node)> EnsureHierarchyNode(AskDelphiContentAPIContext context, string hierarchyTitle, string path, bool addIfMissing)
    {
        logger.LogInformation("Ensuring hierarchy with name {HierarchyName} exists for project {Project} on tenant {Tenant}", hierarchyTitle, context.ProjectId, context.TenantId);

        // Search the content design for the IDs of hierarchy-type topic types
        ContentDesign contentDesign = await contentDesignService.FetchContentDesign(context);
        IEnumerable<Guid> hierarchyTypes = contentDesign.TopicTypes.Where(t => t.Namespace == AskDelphiNamespaces.DoppioHierarchy)?.Select(x => x.Key)
            ?? throw new InvalidOperationException("Project needs content design with hierarchy support");

        // Ensure the hierarchy exists
        TopicVersionIdentifier? hierarchyTopicId = await FindHierarchyTopic(context, hierarchyTitle, hierarchyTypes.ToArray());
        if (addIfMissing && hierarchyTopicId == null)
        {
            hierarchyTopicId = await topicService.CreateTopic(context, hierarchyTitle, hierarchyTypes.First());
        }

        // If we still don't have a hierarchy, we can't proceed
        if (hierarchyTopicId == null)
        {
            throw new InvalidOperationException($"Could not find or create hierarchy named '{hierarchyTitle}', check ACLs");
        }

        // Load the hierarchy topic
        GetTopicContentPartsResponse content = await topicService.GetTopicParts(context, hierarchyTopicId.TopicGuid, hierarchyTopicId.TopicVersionGuid);

        // In the part structure, go find the tree editor part
        TopicPart treeEditorPart = content.TopicEditorData.Groups?.FirstOrDefault(g => g.PartGroupId == "content")?.Parts?.FirstOrDefault(p => p.PartId == "tree-editor")
            ?? throw new InvalidOperationException("Required element missing from hierarchy structure.");
        TopicPartFieldEditor treeEditorData = treeEditorPart?.Editors.FirstOrDefault(e => e.EditorFieldId == "tree-editor")
            ?? throw new InvalidOperationException("Required element missing from hierarchy structure.");
        List<TreeValueData> treeEditorDataValue = treeEditorData?.Value?.Tree
            ?? throw new InvalidOperationException("Required element missing from hierarchy structure.");

        // Look in the tree for the requested node, creating it if necessary
        (HierarchyNodeData node, bool wasCreated) = await EnsureNodeExists(context, treeEditorDataValue, path.Split('/'), addIfMissing);

        if (wasCreated)
        {
            // We created a new node, so we need to save the topic back

            // First check out the topic
            Guid topicVersion = await workflowService.CheckOutDefaultEditingStageForTopic(context, hierarchyTopicId.TopicGuid);
            hierarchyTopicId.TopicVersionGuid = topicVersion;

            // Request overwrite of the part
            await topicService.UpdateTopicPart(context, hierarchyTopicId.TopicGuid, hierarchyTopicId.TopicVersionGuid, treeEditorPart);

            // Check the topic back in
            await workflowService.CheckInAsDefaultEditingStage(context, hierarchyTopicId.TopicGuid, hierarchyTopicId.TopicVersionGuid);
        }

        return (hierarchyTopicId, node);
    }

    private async Task<(HierarchyNodeData node, bool updated)> EnsureNodeExists(AskDelphiContentAPIContext context, List<TreeValueData> treeEditorDataValue, string[] pathComponents, bool addIfMissing)
    {
        if (null == pathComponents || pathComponents.Length == 0)
        {
            throw new ArgumentException("Path is empty.", nameof(treeEditorDataValue));
        }

        TreeValueData? node = treeEditorDataValue.FirstOrDefault(t => string.Equals(t.NodeTitle, pathComponents[0], StringComparison.OrdinalIgnoreCase));
        bool wasCreated = false;
        if (node == null)
        {
            treeEditorDataValue.Add(node = new TreeValueData { 
                NodeId = Guid.NewGuid().ToString(),
                NodeTitle = pathComponents[0],                
                Children = new List<TreeValueData>(),
                MoreInformationTopic = new SingleTopicChooserValueData { },
            });
            wasCreated = true;
        }
        if (pathComponents.Length > 1)
        {
            // in case we created this node we will definitely also create the sub-nodes
            return await EnsureNodeExists(context, node.Children, pathComponents[1..], addIfMissing);
        }
        else
        {
            return (node: new HierarchyNodeData { NodeId = new Guid(node.NodeId), Title = node.NodeTitle }, updated: wasCreated);
        }
    }

    public async Task<TopicVersionIdentifier?> FindHierarchyTopic(AskDelphiContentAPIContext context, string title, Guid[] topictypes)
    {
        logger.LogInformation("Searching for hierarchy with name {HierarchyName} for project {Project} on tenant {Tenant}", title, context.ProjectId, context.TenantId);

        using var httpClient = new HttpClient();
        string requestUri = $"{context.ApiServer}v1/tenant/{context.TenantId}/project/{context.ProjectId}/acl/{context.AclEntryId}/topiclist";
        HttpResponseMessage response;
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await context.AuthenticationSource.GetToken(context));

            PostTopicListRequest criteria = new()
            {
                OrderBy = "title",
                Page = 1,
                PageSize = int.MaxValue,
                Query = title,
                TopicTypes = topictypes
            };

            response = await httpClient.PostAsJsonAsync(requestUri, criteria).ConfigureAwait(false);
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
            APIResponse<PostTopicListResponse> apiResponse = System.Text.Json.JsonSerializer.Deserialize<APIResponse<PostTopicListResponse>>(json, CamelCaseNamingPolicy)
                ?? throw new InvalidOperationException("Failed to deserialize response.");
            if (!apiResponse.Success)
            {
                throw new AskDelphiAPIFailedException("API reported failure", new ErrorDetail { Code = apiResponse.ErrorCode, Message = apiResponse.ErrorMessage });
            }
            var topicData = apiResponse?.Response?.TopicList?.Result?.FirstOrDefault();
            if (null != topicData)
            {
                return new TopicVersionIdentifier
                {
                    TopicGuid = topicData.TopicGuid,
                    TopicTitle = topicData.Title,
                    TopicTypeGuid = topicData.TopicTypeKey,
                    TopicVersionGuid = topicData.TopicVersionKey,
                };
            }
            else
            {
                return null;
            }
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Invalid JSON received from API key service.", ex);
        }
    }
}
