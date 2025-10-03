using AskDelphi.Content.API.Data;
using AskDelphiEditingAPI.DTO;
using AskDelphiEditingAPI.DTO.Editors;

namespace AskDelphi.Content.API;

public interface ITopicService
{
    /// <summary>
    /// Creates a new empty topic with the specified title and type in the given project and tenant.
    /// </summary>
    /// <param name="context">API context containing authentication, tenant, project, and ACL information.</param>
    /// <param name="topicTitle">The title of the topic to create.</param>
    /// <param name="topicTypeId">The unique identifier of the topic type.</param>
    /// <returns>The identifier for the newly created topic version.</returns>
    Task<TopicVersionIdentifier> CreateTopic(AskDelphiContentAPIContext context, string topicTitle, Guid topicTypeId);

    /// <summary>
    /// Given a topic version, retrieve the contents of that version.
    /// </summary>
    /// <param name="context">API context containing authentication, tenant, project, and ACL information.</param>
    /// <param name="topicGuid">The unique identifier of the topic.</param>
    /// <param name="topicVersionGuid">The unique identifier of the topic version.</param>
    /// <returns>The content parts of the specified topic version.</returns>
    Task<GetTopicContentPartsResponse> GetTopicParts(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid);

    /// <summary>
    /// Update a part of a topic.
    /// </summary>
    /// <param name="context">API context containing authentication, tenant, project, and ACL information.</param>
    /// <param name="topicGuid">The unique identifier of the topic.</param>
    /// <param name="topicVersionGuid">The unique identifier of the topic version.</param>
    /// <param name="part">The topic part to update.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateTopicPart(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid, TopicPart part);

    /// <summary>
    /// Update the metadata key/value pairs for a topic version. This is free-form but can be used later for searching
    /// for content created in a specific import batch, e.g to remove or alter it for updates.
    /// </summary>
    /// <param name="context">API context containing authentication, tenant, project, and ACL information.</param>
    /// <param name="topicGuid">The unique identifier of the topic.</param>
    /// <param name="topicVersionGuid">The unique identifier of the topic version.</param>
    /// <param name="keyValuePairs">Array of key/value pairs to update as metadata for the topic version.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateTopicMetadata(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid, AskDelphiEditingAPI.DTO.Shared.KeyValuePair[] keyValuePairs);

    /// <summary>
    /// Creates a relation from one topic version to another, using the specified relation type.
    /// </summary>
    /// <param name="context">API context containing authentication, tenant, project, and ACL information.</param>
    /// <param name="sourceTopicId">The identifier of the source topic version.</param>
    /// <param name="targetTopicId">The identifier of the target topic version.</param>
    /// <param name="relationType">The type of relation to create between the topics.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddRelation(AskDelphiContentAPIContext context, TopicVersionIdentifier sourceTopicId, TopicVersionIdentifier targetTopicId, GetContentDesignResponse.TopicTypeRelation relationType);

    /// <summary>
    /// Tags the topic as requested.
    /// </summary>
    /// <param name="context">API context containing authentication, tenant, project, and ACL information.</param>
    /// <param name="sourceTopicId">The identifier of the topic version to tag.</param>
    /// <param name="hierarchyTopicData">The identifier of the hierarchy topic to use for tagging.</param>
    /// <param name="nodeId">The unique identifier of the hierarchy node to tag with.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddTag(AskDelphiContentAPIContext context, TopicVersionIdentifier sourceTopicId, TopicVersionIdentifier hierarchyTopicData, Guid nodeId);
}
