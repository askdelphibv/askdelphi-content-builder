using AskDelphi.Content.API;
using AskDelphi.Content.API.Data;
using AskDelphi.Content.API.Services.Level0;
using AskDelphiEditingAPI.DTO;
using AskDelphiEditingAPI.DTO.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder.ProgramSteps;

/// <summary>
/// This source file contains example code of how to take a content structure and from that create topics with 
/// content and relations, and tag those to their respecive hierarchies.
/// </summary>
#pragma warning disable CS9107 // The base class indeed also stores this parameter, which is really not a problem in this case.
public class CreateDigitaleCoachProcessesSample(ILogger<LoadMasterData> logger, IContentDesignService contentDesignService, IWorkflowService workflowService, ITopicService topicService) : ContentProgramStepBase(logger, contentDesignService, workflowService, topicService), IProgramStep<ProgramState>
#pragma warning restore CS9107 
{
    public async Task<ProgramState> Run(AskDelphiContentAPIContext context, ProgramState state)
    {
        foreach (var process in state.Homepage.processes)
        {
            TopicVersionIdentifier processIdentifier = await CreateDigitaleCoachSampleProcess(context, state, process);
            state.CreatedProcesses.Add((processIdentifier, process));
        }
        return state;
    }

    // ==================================================
    // EXAMPLE: Creating a topic with content (full flow)
    // ==================================================
    private async Task<TopicVersionIdentifier> CreateDigitaleCoachSampleProcess(AskDelphiContentAPIContext context, ProgramState state, ProgramState.ProcessDefinition process)
    {
        // Use the content design to look up the preferred topic type for processes, we can do this either by
        // the display name (shown in the UI), by namespace (see AskDelphiNamespaces) or by Title (the internal name).
        // Generally speaking the Title is the most stable as it will never change once a content design is established
        // and is a name that was chosen whn the topic type was created.
        //
        // Here we use the display name as it's more readable in this sample code.
        ContentDesign contentDesign = await contentDesignService.FetchContentDesign(context);
        GetContentDesignResponse.TopicType topicType = contentDesign.TopicTypes.Single(x => x.Title == "Skill area");

        // =============
        // CREATION STEP
        // =============

        // The title and the topic type is all we need to create a new topic, the rest of the content will be added later.
        // In return we will get a topic guid and a topic version. The created topic will be in the checked in (read-only)
        // state and will initially be in the draft stage.
        TopicVersionIdentifier createdTopicId = await topicService.CreateTopic(context, process.title, topicType.Key);

        // Before we can make changes the topic needs to be checked out. This will create a new version of the topic
        // with its own topic version guid. This version will be in the checked out (unlocked) state and will
        // not have been assigned any workflow stage. This copy is personal to the user who is checking the content
        // out and no other user will be able to edit this version until it is checked in.
        Guid topicVersion = await workflowService.CheckOutDefaultEditingStageForTopic(context, createdTopicId.TopicGuid);
        createdTopicId.TopicVersionGuid = topicVersion;

        // ==============
        // RELATIONS STEP
        // ==============

        // Before we add the content (the order is not important, we could have done that later) let's create the tasks
        // that are part of this process.
        foreach (var task in process.tasks)
        {
            // Create the task topic. This will after creation still be unlinked, so we'll need to add a relation from the
            // process to the task.
            TopicVersionIdentifier taskIdentifier = await CreateDigitaleCoachSampleTask(context, state, task);

            // Relations are shown catgeorized in the sidebar of the topic editor and also in the publication. The category
            // is defined by the pyramid level. In the content design per topic type there is a list of possible outgoing
            // relations with a mapping to the pyramid level. Here we look up the relation type that maps to the "Task" level.
            //
            // Note that not all topiuc types can be freely linked at all levels. There is a defined set of allowed topic
            // types per relation, this is defined via in the topic type group that is assigned to the relation.
            //
            // Also note that some internal relation types will not have a pyramid level because they are neither presented
            // nor interactively managed via the relation editor in the sidebar.
            GetContentDesignResponse.TopicTypeRelation? taskRelationType = topicType.Relations.First(x => x.PyramidLevelTitle == "Task");
            await topicService.AddRelation(context, createdTopicId, taskIdentifier, taskRelationType);
        }

        // ============
        // CONTENT STEP
        // ============

        // The full content structure of fthe topic is available via GetTopicParts. This will include editor definitions
        // with their current values for all editable parts of the content, albeit not for tags and for relations.
        GetTopicContentPartsResponse content = await topicService.GetTopicParts(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid);

        // In the part structure, go find the rich text editor part for this topic. Note that the editor structure and
        // part IDs are different for each topic type namespace. The topic type namespace identifies the generic type of 
        // the topic, the topic type itself defines the practical use by defining the incoming and outgoing relations
        // and the naming of the topic type, i.e. This is a "http://tempuri.org/imola-skill-area" type topic so the 
        // rich text is in the "content" tab in a part named "body" and is in a field called "body" that has a "RichTextEditor"
        // type.
        // so: 1. find the content group, 2. find the body part, 
        AskDelphiEditingAPI.DTO.Editors.TopicPart? part = content.TopicEditorData.Groups?.FirstOrDefault(g => g.PartGroupId == "content")?.Parts?.FirstOrDefault(p => p.PartId == "body")
            ?? throw new InvalidOperationException("Required element missing from data structure.");
        // 3. find the body editor and assign it the new value
        part.Editors.FirstOrDefault(e => e.EditorFieldId == "body")!.Value!.RichTextEditor.Value = process.htmlBody;

        // The topic is checked out, so we can now update the part with the changed content. Updates are done per part,
        // so you can safely update any part without affecting other parts. You can even build a part structure without
        // first fetching the cusrrent values, but that is more complex as you need to ensure that all required parts
        // and identifiers are correctly set.
        await topicService.UpdateTopicPart(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid, part);

        // ========
        // TAG STEP
        // ========
        await TagTopicToNodes(context, state, topicType, createdTopicId, process.tags);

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
            new AskDelphiEditingAPI.DTO.Shared.KeyValuePair{ Key="External-Source-Id", Value=process.sourceId},
            new AskDelphiEditingAPI.DTO.Shared.KeyValuePair{ Key="External-Batch-Id", Value=state.BatchId},
            new AskDelphiEditingAPI.DTO.Shared.KeyValuePair{ Key=$"External-Batch-{state.BatchId}", Value = process.sourceId},
        ]);

        // =============
        // CHECK IN STEP
        // =============

        // We're done editing the topic, its relations and parts, so we can check the content back in.
        await workflowService.CheckInAsDefaultEditingStage(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid);

        return createdTopicId;
    }

    // ====================================================================================
    // EXAMPLE: Creating a topic with content (separating common logic from specific logic)
    // ====================================================================================

    // THE BELOW METHODS FOLLW THE SAME PATTERN AS CreateDigitaleCoachSampleProcess BUT USE THE GENERIC METHOD FOR
    // CREATING THE TOPIC AND MANAGING THE WORKFLOW SURROUNDING SINGLE TOPICS
    private async Task<TopicVersionIdentifier> CreateDigitaleCoachSampleTask(AskDelphiContentAPIContext context, ProgramState state, ProgramState.TaskDefinition task)
    {
        return await GenericCreateTopic(context, state, task.title, "Task", task.sourceId,
            async (context, state, topicType, createdTopicId) =>
            {
                // ==============
                // RELATIONS STEP
                // ==============
                foreach (var action in task.actions)
                {
                    TopicVersionIdentifier taskIdentifier = await CreateDigitaleCoachSampleAction(context, state, action);

                    GetContentDesignResponse.TopicTypeRelation? taskRelationType = topicType.Relations.First(x => x.PyramidLevelTitle == "Action");
                    await topicService.AddRelation(context, createdTopicId, taskIdentifier, taskRelationType);
                }

                // ============
                // CONTENT STEP
                // ============
                GetTopicContentPartsResponse content = await topicService.GetTopicParts(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid);
                AskDelphiEditingAPI.DTO.Editors.TopicPart? part = content.TopicEditorData.Groups?.FirstOrDefault(g => g.PartGroupId == "content")?.Parts?.FirstOrDefault(p => p.PartId == "body")
                  ?? throw new InvalidOperationException("Required element missing from data structure.");

                part.Editors.FirstOrDefault(e => e.EditorFieldId == "body")!.Value!.RichTextEditor.Value = task.htmlBody;

                // Request overwrite of the part
                await topicService.UpdateTopicPart(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid, part);

                // ========
                // TAG STEP
                // ========
                await TagTopicToNodes(context, state, topicType, createdTopicId, task.tags);
            });
    }

    private async Task<TopicVersionIdentifier> CreateDigitaleCoachSampleAction(AskDelphiContentAPIContext context, ProgramState state, ProgramState.ActionDefinition action)
    {
        return await GenericCreateTopic(context, state, action.title, "Action", action.sourceId,
            async (context, state, topicType, createdTopicId) =>
            {
                // ============
                // CONTENT STEP
                // ============
                GetTopicContentPartsResponse content = await topicService.GetTopicParts(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid);

                AskDelphiEditingAPI.DTO.Editors.TopicPart? part = content.TopicEditorData.Groups?.FirstOrDefault(g => g.PartGroupId == "content")?.Parts?.FirstOrDefault(p => p.PartId == "body")
                    ?? throw new InvalidOperationException("Required element missing from data structure.");

                part.Editors.FirstOrDefault(e => e.EditorFieldId == "body")!.Value!.RichTextEditor.Value = action.htmlBody;

                // Request overwrite of the part
                await topicService.UpdateTopicPart(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid, part);

                // ========
                // TAG STEP
                // ========
                await TagTopicToNodes(context, state, topicType, createdTopicId, action.tags);
            });
    }
}
