using AskDelphiEditingAPI.DTO.Topic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Response object returned from tagging topics to single node
    /// Contains the tagging result that the user requested
    /// </summary>
    public class PutUpdateNodeTagForTopicsResponse
    {
        /// <summary>
        /// List of topics that are processed with corresponding statuses
        /// </summary>
        public IEnumerable<ResponseTopicTagResult> TopicTagResults { get; set; }
    }


}
