using AskDelphi.Content.API;
using AskDelphi.Content.API.Data;
using AskDelphi.Content.API.Services.Level0;
using AskDelphiEditingAPI.DTO;
using AskDelphiEditingAPI.DTO.Editors;
using AskDelphiEditingAPI.DTO.HomepageTopicDTO.Requests;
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
/// This source file contains example code of how to create a homepage for a process.
/// </summary>
#pragma warning disable CS9107 // The base class indeed also stores this parameter, which is really not a problem in this case.
public class CreateDigitaleCoachHomepageSample(ILogger<LoadMasterData> logger, IContentDesignService contentDesignService, IWorkflowService workflowService, ITopicService topicService, IHomepageService homepageService) : ContentProgramStepBase(logger, contentDesignService, workflowService, topicService), IProgramStep<ProgramState>
#pragma warning restore CS9107 
{
    public async Task<ProgramState> Run(AskDelphiContentAPIContext context, ProgramState state)
    {
        TopicVersionIdentifier createdCollectionTopicId = await GenericCreateTopic(context, state, "Sample collection", "Collection", state.Homepage.sourceId,
            async (context, state, topicType, createdTopicId) =>
            {
                // The full content structure of fthe topic is available via GetTopicParts. This will include editor definitions
                // with their current values for all editable parts of the content, albeit not for tags and for relations.
                GetTopicContentPartsResponse content = await topicService.GetTopicParts(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid);

                // Find the items part in the template and add the process topics to that
                var part = content.TopicEditorData.Groups.SelectMany(x => x.Parts).Single(x => x.PartId == "items-part");
                var editor = part.Editors.Single(x => x.EditorFieldId == "items-part-editor");
                editor.Value.List.Values = CreateListValues(state);

                await topicService.UpdateTopicPart(context, createdTopicId.TopicGuid, createdTopicId.TopicVersionGuid, part);
            });

        await GenericCreateTopic(context, state, state.Homepage.title, ["Digitale Coach Homepagina", "Homepage"], state.Homepage.sourceId,
            // A homepage is just a t opic of the type homepage. There is a separate API to manage homepage tabs and content
            // though.
            async (context, state, topicType, createdTopicId) =>
            {
                // ============
                // CONTENT STEP
                // ============
                PostStoreHomepageTabContentRequest request = new()
                {
                    Data = new AskDelphiEditingAPI.DTO.HomepageTopicDTO.Models.RequestHomepageTabContentUpdateModel
                    {
                        SelectedTabLayout = "1-column",
                        Columns = [
                            new() {
                                ColumnId = Guid.NewGuid(),
                                Groups = [
                                    new() {
                                        GroupId = Guid.NewGuid(),
                                        CustomClassNames = "custom-css-class-for-group",
                                        GroupType = "fixeditems",
                                        Label = "Sample group label",
                                        SelectedLayoutName = "Layout 1",
                                        SelectedGridLayout = "",
                                        NumberOfRows = 0,
                                        Items = [
                                            new() {
                                                CustomClassNames = "custom-css-class-for-item",
                                                ItemId = Guid.NewGuid(),
                                                TargetTopicId = createdCollectionTopicId.TopicGuid,
                                            }]
                                    }
                                    ]
                            }
                            ]
                    }
                };
                await homepageService.StoreHomepageTabContent(context, createdTopicId, request);

                // ========
                // TAG STEP
                // ========
                await TagTopicToNodes(context, state, topicType, createdTopicId, state.Homepage.tags);
            });

        return state;
    }

    private static EditorValue[] CreateListValues(ProgramState state)
    {
        return state.CreatedProcesses.Select((x) => new EditorValue()
        {
            List = new AskDelphiEditingAPI.DTO.Editors.ListEditor.ListValueData
            {
                Id = Guid.NewGuid().ToString(),
                Values = [
                    new EditorValue {
                        EditorFieldId = "items-part-item-title",
                        String = new StringValueData { Value = x.definition.title, Markup = x.definition.title }
                    },
                    new EditorValue {
                        EditorFieldId = "items-part-item-css-class",
                        String = new StringValueData { Value = "custom-item-css-class", Markup = "custom-item-css-class"}
                    },
                    new EditorValue {
                        EditorFieldId = "items-part-item-button-label",
                        String = new StringValueData { Value = "Open", Markup = "Open" }
                    },
                    new EditorValue {
                        EditorFieldId = "items-part-item-target-topic",
                        SingleTopic = new SingleTopicChooserValueData { TopicId = x.process.TopicGuid.ToString() }
                    },
                    new EditorValue {
                        EditorFieldId = "items-part-item-media-topic",
                        SingleTopic = new SingleTopicChooserValueData { TopicId = null }
                    },
                    new EditorValue {
                        EditorFieldId = "items-part-item-description",
                        RichTextEditor = new RichTextValueData {  Value = "<html><body></body></html>" }
                    },
                ]
            }
        }).ToArray();
    }
}
