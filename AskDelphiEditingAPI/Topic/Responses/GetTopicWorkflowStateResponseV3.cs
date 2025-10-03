using AskDelphiEditingAPI.DTO.Topic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Response object containing information about topic state
    /// </summary>
    public class GetTopicWorkflowStateResponseV3
    {
        /// <summary>
        /// Contains information about topic state
        /// </summary>
        public ResponseTopicStateModel Data { get; set; }

        /// <summary>
        /// Contains the error code (if any) indicating why the user is not authorised to edit the topic
        /// </summary>
        public string CanEditErrorCode { get; set; }

    }
}
