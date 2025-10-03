using AskDelphi.Content.API;
using AskDelphi.Content.API.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder.ProgramSteps;

public class CreateHierarchyNodesForTags(ILogger<CreateHierarchyNodesForTags> logger, IHierarchyService hierarchyService) : IProgramStep<ProgramState>
{
    public async Task<ProgramState> Run(AskDelphiContentAPIContext context, ProgramState state)
    {
        foreach (ProgramState.TaxonomyNode node in state.TaxonomyNodes)
        {
            // Ensure the hierarchy exists and that the node exists inside the hierarchy
            (TopicVersionIdentifier hierarchy, HierarchyNodeData node) apiNode = await hierarchyService.EnsureHierarchyNode(context, node.Taxonomy, node.Node, addIfMissing: true);
            node.HierarchyTopicData = apiNode.hierarchy;
            node.HierarchyNodeData = apiNode.node;
        }
        return state;
    }
}
