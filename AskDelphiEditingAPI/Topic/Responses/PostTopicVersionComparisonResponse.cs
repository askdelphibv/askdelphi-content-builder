using AskDelphiEditingAPI.DTO.Topic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Response object containing topic details at two versions
    /// </summary>
    public class PostTopicVersionComparisonResponse
    {

        /// <summary>
        /// Topic details at version
        /// </summary>
        public ResponseTopicVersionDetails Version1 { get; set; }
        /// <summary>
        /// Topic details at version
        /// </summary>
        public ResponseTopicVersionDetails Version2 { get; set; }
    }
}
