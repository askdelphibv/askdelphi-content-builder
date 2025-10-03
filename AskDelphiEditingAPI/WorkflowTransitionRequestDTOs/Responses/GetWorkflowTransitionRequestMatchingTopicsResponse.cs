using AskDelphiEditingAPI.DTO.WorkflowTransitionRequestDTOs.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.WorkflowTransitionRequestDTOs.Responses
{
    /// <summary>
    /// Contains mathing topics response
    /// </summary>
    public class GetWorkflowTransitionRequestMatchingTopicsResponse
    {
        /// <summary>
        /// Contains collection of matching topics for this workflow transition request
        /// </summary>
        public List<ResponseWorkflowTransitionRequestMatchingTopicDisplayModel> Data { get; set; }
    }
}
