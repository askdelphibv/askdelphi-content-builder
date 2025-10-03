using AskDelphi.Content.API;
using AskDelphi.Content.API.Data;
using AskDelphiEditingAPI.DTO;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder.ProgramSteps
{
    /// <summary>
    /// Base class for steps managing topic content
    /// </summary>
    public class ContentProgramStepBase(ILogger logger, IContentDesignService contentDesignService, IWorkflowService workflowService, ITopicService topicService)
    {
        // A delegate type to represent the method that creates content and relations for a topic.
        protected delegate Task CreateTopicContentAndRelations(AskDelphiContentAPIContext context, ProgramState state, GetContentDesignResponse.TopicType topicType, TopicVersionIdentifier sourceTopicId);

        protected async Task<TopicVersionIdentifier> GenericCreateTopic(AskDelphiContentAPIContext context, ProgramState state, string topicTitle, string[] topicTypeTitles, string sourceId, CreateTopicContentAndRelations createTopicContentAndRelations)
        {
            foreach (string topicTypeTitle in topicTypeTitles)
            {
                ContentDesign contentDesign = await contentDesignService.FetchContentDesign(context);
                GetContentDesignResponse.TopicType topicType = contentDesign.TopicTypes.Single(x => x.Title == topicTypeTitle);
                if (null != topicType)
                {
                    var result = await GenericCreateTopic(context, state, topicTitle, topicTypeTitle, sourceId, createTopicContentAndRelations);
                    logger.LogInformation("=====\r\n=====\r\n===== [!] Created homepage topic '{TopicTitle}' of type '{TopicType}' with ID {TopicId} (version {TopicVersion})\r\n=====", topicTitle, topicTypeTitle, result.TopicGuid, result.TopicVersionGuid);
                    return result;
                }
            }
            throw new InvalidOperationException($"None of the specified topic types '{string.Join(", ", topicTypeTitles)}' were found in the content design.");
        }

        // This is the same method but using a delegate to create the content and relations, making it easier to re-use
        // for creating other types of content as we demonstrate below for creating ACTION and TASK topics.
        protected async Task<TopicVersionIdentifier> GenericCreateTopic(AskDelphiContentAPIContext context, ProgramState state, string topicTitle, string topicTypeTitle, string sourceId, CreateTopicContentAndRelations createTopicContentAndRelations)
        {
            // Use the content design to look up the preferred topic type for processes, we can do this either by
            // the display name (shown in the UI), by namespace (see AskDelphiNamespaces) or by Title (the internal name).
            // Generally speaking the Title is the most stable as it will never change once a content design is established
            // and is a name that was chosen whn the topic type was created.
            //
            // Here we use the display name as it's more readable in this sample code.
            ContentDesign contentDesign = await contentDesignService.FetchContentDesign(context);
            GetContentDesignResponse.TopicType topicType = contentDesign.TopicTypes.Single(x => x.Title == topicTypeTitle);

            // =============
            // CREATION STEP
            // =============

            // The title and the topic type is all we need to create a new topic, the rest of the content will be added later.
            // In return we will get a topic guid and a topic version. The created topic will be in the checked in (read-only)
            // state and will initially be in the draft stage.
            TopicVersionIdentifier createdTopicId = await topicService.CreateTopic(context, topicTitle, topicType.Key);

            // Before we can make changes the topic needs to be checked out. This will create a new version of the topic
            // with its own topic version guid. This version will be in the checked out (unlocked) state and will
            // not have been assigned any workflow stage. This copy is personal to the user who is checking the content
            // out and no other user will be able to edit this version until it is checked in.
            Guid topicVersion = await workflowService.CheckOutDefaultEditingStageForTopic(context, createdTopicId.TopicGuid);
            createdTopicId.TopicVersionGuid = topicVersion;

            // ==========================
            // RELATIONS AND CONTENT STEP
            // ==========================

            await createTopicContentAndRelations(context, state, topicType, createdTopicId);

            // =============
            // METADATA STEP
            // =============

            // As a next step we will apply some custom metadata to the topic. This is free-form key/value pairs that
            // can be used to store additional information with the topic version. In this case we store the source ID
            // and the batch ID of the import. This will allow us to later search for all content that was created
            // in this run and either delete or replace it.
            //
            // AskDelphi will never process your metadata, it's entirely for your own use. The metadata is maintained
            // though over topic versions so there is no need to re-apply it when a new version is created later.
            await topicService.UpdateTopicMetadata(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid, [
                new AskDelphiEditingAPI.DTO.Shared.KeyValuePair{ Key="External-Source-Id", Value = sourceId},
                new AskDelphiEditingAPI.DTO.Shared.KeyValuePair{ Key="External-Batch-Id", Value = state.BatchId},
                new AskDelphiEditingAPI.DTO.Shared.KeyValuePair{ Key=$"External-Batch-{state.BatchId}", Value = sourceId},
            ]);

            // =============
            // CHECK IN STEP
            // =============

            // We're done editing the topic, its relations and parts, so we can check the content back in.
            await workflowService.CheckInAsDefaultEditingStage(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid);

            return createdTopicId;
        }

        /// <summary>
        /// Tag the specified topic to the specified hierarchy nodes (tags) using the HierarchyName:Path notation in the tag strings.
        /// </summary>
        protected async Task TagTopicToNodes(AskDelphiContentAPIContext context, ProgramState state, GetContentDesignResponse.TopicType topicType, TopicVersionIdentifier createdTopicId, string[] tags)
        {
            // Topics can be tagged to hierarchy nodes. This is done via a special type of relation that is managed via the tag API
            // and not via the relation API. The reason for this is that tagging has special UI treatment and is often used in filtering.
            // In this sample code tags are applied one at a time. For better performance, the API also supports applying multiple tags
            // in one call, which we would stronly encourage people to do instead in high volume situations.
            foreach (string tag in tags)
            {
                ProgramState.TaxonomyNode selectedNode = FindCachedTagInfoInState(state, tag);
                await topicService.AddTag(context, createdTopicId, selectedNode.HierarchyTopicData!, selectedNode.HierarchyNodeData!.NodeId);
            }
        }


        /// <summary>
        /// In a previous step, we took our list of 'desired' taxonomy nodes and ensured they all were created as hierarchy
        /// nodes in the AskDelphi project. The results of that operation were cached in the ProgramState so we can
        /// now look up the topic version and node ID for each tag we want to apply to a topic.
        /// </summary>
        private static ProgramState.TaxonomyNode FindCachedTagInfoInState(ProgramState state, string tag)
        {
            (string hierarchy, string path) = tag.Split(":", 2) switch
            {
                var parts when parts.Length == 2 => (parts[0], parts[1]),
                _ => throw new InvalidOperationException($"Tag '{tag}' is not in the expected format 'Hierarchy:Path/To/Node'"),
            };

            ProgramState.TaxonomyNode selectedNode = state.TaxonomyNodes.FirstOrDefault(n => n.Taxonomy == hierarchy && n.Node == path)
                ?? throw new InvalidOperationException($"Tag '{tag}' does not match any known taxonomy node.");
            return selectedNode;
        }
    }
}
