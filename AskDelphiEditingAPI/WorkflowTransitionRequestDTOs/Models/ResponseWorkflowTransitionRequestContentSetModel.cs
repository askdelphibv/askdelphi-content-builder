using AskDelphiEditingAPI.DTO.Project.Models;
using AskDelphiEditingAPI.DTO.Shared;
using AskDelphiEditingAPI.DTO.Shared.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.WorkflowTransitionRequestDTOs.Models
{
    /// <summary>
    /// Contains content set rules defined for this workflow transition request
    /// </summary>
    public class ResponseWorkflowTransitionRequestContentSetModel : ResponseWorkflowTransitionRequestBaseModel
    {
        /// <summary>
        /// Content set definition
        /// </summary>
        /// <remarks>
        /// Used to idetify the topics to which this request will apply
        /// </remarks>
        public List<ResponseContentSetRuleModel> ContentSetRules { get; set; }

        /// <summary>
        /// Collection of all non-deleted topic types for this project
        /// </summary>
        public List<ResponseTopicTypeDescriptor> ExistingTopicTypes { get; set; }

        /// <summary>
        /// Collection of existing hierarchy tags for this project
        /// </summary>
        public List<ResponseTagModelBase> ExistingTags { get; set; }
    }
}
