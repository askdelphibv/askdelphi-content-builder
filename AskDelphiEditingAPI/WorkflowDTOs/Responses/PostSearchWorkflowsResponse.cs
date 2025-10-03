using AskDelphiEditingAPI.DTO.WorkflowDTOs.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.WorkflowDTOs.Responses
{
    /// <summary>
    /// Response object from searching workflows
    /// </summary>
    public class PostSearchWorkflowsResponse
    {
        public PostSearchWorkflowsResponse()
        {
        }

        /// <summary>
        /// Collection of workflow entries
        /// </summary>
        public List<ResponseWorkflowSearchResult> Data { get; set; }
    }
}
