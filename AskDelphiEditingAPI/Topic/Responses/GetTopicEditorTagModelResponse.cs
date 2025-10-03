using AskDelphiEditingAPI.DTO.Topic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Contains all information about topic tags, required to perform tagging operations
    /// </summary>
    public class GetTopicEditorTagModelResponse
    {
        /// <summary>
        /// Contains the topic editor tag model
        /// </summary>
        public ResponseTopicEditorTagModel Data { get; set; }
    }
}
