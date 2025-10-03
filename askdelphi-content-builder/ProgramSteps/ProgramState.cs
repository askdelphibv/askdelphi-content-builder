using AskDelphi.Content.API.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace askdelphi_content_builder.ProgramSteps;

/// <summary>
/// All styate information used and built up during the execution of the program steps. This largely should be the
/// output of an external tool or system.
/// </summary>
public class ProgramState
{
    /// <summary>
    /// Will uniquely identify the batch as part of which the content gets imported. This number gets stored as metadata
    /// inside each of the created topics and can be used later to find all content created as part of this batch.
    /// </summary>
    public string BatchId = Guid.NewGuid().ToString();

    /// <summary>
    /// Definition of the hierarchy nodes used in this import. These will be added to the project in the 
    /// CreateHierarchyNodesForTags example code.
    /// </summary>
    public List<TaxonomyNode> TaxonomyNodes = [
        new TaxonomyNode("Middelen", "Middel A"),
        new TaxonomyNode("Middelen", "Middel B"),
        new TaxonomyNode("Middelen", "Middel C"),
        new TaxonomyNode("Middelen", "Middel D"),
        new TaxonomyNode("Ketens", "Keten A"),
        new TaxonomyNode("Ketens", "Keten B"),
        new TaxonomyNode("Ketens", "Keten C"),
        new TaxonomyNode("Ketens", "Keten D"),
        new TaxonomyNode("Voorbeeld", "Gebouwen/Winkels"),
        new TaxonomyNode("Voorbeeld", "Gebouwen/Huizen"),
        new TaxonomyNode("Voorbeeld", "Gebouwen/Bedrijven"),
        new TaxonomyNode("Voorbeeld", "Gebouwen/Kerken"),
        new TaxonomyNode("Voorbeeld", "Objecten/Standbeelden"),
        new TaxonomyNode("Voorbeeld", "Objecten/Banken"),
        new TaxonomyNode("Voorbeeld", "Objecten/Verkeersborden"),
        new TaxonomyNode("Voorbeeld", "Concepten"),
        ];

    /// <summary>
    /// This will be used to store the processes created in CreateDigitaleCoachProcessesSample
    /// </summary>
    public List<(TopicVersionIdentifier process, ProcessDefinition definition)> CreatedProcesses = [];


    /// <summary>
    /// Sample process structure to create during this import. In a realistic scenario this would be the output
    /// from some other tool or system. The source ID we use set to Guid.NewGuid().ToString() here would be the
    /// unique identifier of the content in the source system, allowing us to identify it later if we need to.
    /// </summary>
    public ProcessDefinition SampleProcess1 => new ProcessDefinition(Guid.NewGuid().ToString(), 
        ["Middelen:Middel A", "Ketens:Keten A", "Voorbeeld:Gebouwen/Bedrijven"],
        "Sample process 1",
        "<h1>This is a sample process</h1>",   
        new Area(0, 0, 100, 100),
        [
        new TaskDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Gebouwen/Winkels"], "Task 1", "<p>This is task 1</p>", [
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Gebouwen/Winkels"], "Action 1.1", "<p>This is action 1.1</p>"),
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Gebouwen/Winkels"], "Action 1.2", "<p>This is action 1.2</p>"),
            ]),
        new TaskDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Gebouwen/Huizen"], "Task 2", "<p>This is task 2</p>", [
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Gebouwen/Huizen"], "Action 2.1", "<p>This is action 2.1</p>"),
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Gebouwen/Huizen"], "Action 2.2", "<p>This is action 2.2</p>"),
            ]),
        ]);

    /// <summary>
    /// Sample process structure to create during this import. In a realistic scenario this would be the output
    /// from some other tool or system. The source ID we use set to Guid.NewGuid().ToString() here would be the
    /// unique identifier of the content in the source system, allowing us to identify it later if we need to.
    /// </summary>
    public ProcessDefinition SampleProcess2 => new ProcessDefinition(Guid.NewGuid().ToString(),
        ["Middelen:Middel B", "Ketens:Keten A", "Voorbeeld:Objecten/Standbeelden"],
        "Sample process 2",
        "<h1>This also is a sample process</h1>",
        new Area(100, 0, 100, 100),
        [
        new TaskDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Objecten/Standbeelden"], "Task 21", "<p>This is task 21</p>", [
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Objecten/Standbeelden"], "Action 21.1", "<p>This is action 21.1</p>"),
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Objecten/Standbeelden"], "Action 21.2", "<p>This is action 21.2</p>"),
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Objecten/Standbeelden"], "Action 21.3", "<p>This is action 21.3</p>"),
            ]),
        new TaskDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Objecten/Verkeersborden"], "Task 22", "<p>This is task 22</p>", [
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Objecten/Verkeersborden"], "Action 22.1", "<p>This is action 22.1</p>"),
            new ActionDefinition(Guid.NewGuid().ToString(), ["Voorbeeld:Objecten/Verkeersborden"], "Action 22.2", "<p>This is action 22.2</p>"),
            ]),
        ]);

    /// <summary>
    /// Sample homepage structure to create during this import. In a realistic scenario this would be the output
    /// from some other tool or system. The source ID we use set to Guid.NewGuid().ToString() here would be the
    /// unique identifier of the content in the source system, allowing us to identify it later if we need to.
    /// 
    /// This homepage and all its ocntent is actually created in the CreateDigitaleCoachProcessesSample example code.
    /// </summary>
    public HomepageDefinition Homepage => new HomepageDefinition(Guid.NewGuid().ToString(), ["Middelen:Middel A", "Ketens:Keten A", "Middelen:Middel B", "Ketens:Keten B"], "Sample Digital Coach",
        [SampleProcess1, SampleProcess2]);

    // ================================================================================================
    // Data structures used in this import to define the taxonomies and nodes we want to create and the
    // content struture that we build.
    // ================================================================================================

    public class TaxonomyNode(string taxonomy, string node)
    {
        public string Taxonomy => taxonomy;
        public string Node => node;

        public TopicVersionIdentifier? HierarchyTopicData;
        public HierarchyNodeData? HierarchyNodeData;
    }

    public record HomepageDefinition(string sourceId, string[] tags, string title, List<ProcessDefinition> processes);
    public record ProcessDefinition(string sourceId, string[] tags, string title, string htmlBody, Area imageMapArea, List<TaskDefinition> tasks);
    public record TaskDefinition(string sourceId, string[] tags, string title, string htmlBody, List<ActionDefinition> actions);
    public record ActionDefinition(string sourceId, string[] tags, string title, string htmlBody);
    public record Area(int x, int y, int width, int height);
}
