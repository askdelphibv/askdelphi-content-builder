using AskDelphiEditingAPI.DTO.Shared.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AskDelphiEditingAPI.DTO.WorkflowTransitionRequestDTOs.Requests
{
    /// <summary>
    /// Request with content set rules json definition
    /// </summary>
    public class PutUpdateWorkflowTransitionRequestContentSetRulesRequest
    {
        /// <summary>
        /// Content set rules
        /// </summary>
        public List<RequestContentSetRuleModel> Rules { get; set; }
    }
}
