using AskDelphi.Content.API;
using AskDelphiEditingAPI.DTO.WorkflowDTOs.Responses;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder.ProgramSteps;

public class WorkflowOperations(ILogger<CreateHierarchyNodesForTags> logger, IWorkflowService workflowService) : IProgramStep<ProgramState>
{
    public async Task<ProgramState> Run(AskDelphiContentAPIContext context, ProgramState state)
    {
        PostSearchWorkflowsResponse workflows = await workflowService.GetWorkflows(context);
        logger.LogInformation("Workflows: {Workflows}", workflows);

        GetWorkflowByIdResponse workflow = await workflowService.GetWorkflowById(context, workflows.Data[0].Id);
        logger.LogInformation("Workflow: {Workflow}", workflow);

        return state;
    }
}
