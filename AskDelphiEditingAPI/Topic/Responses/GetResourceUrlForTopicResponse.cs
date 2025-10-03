using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Response object containg resource url for topic
    /// </summary>
    public class GetResourceUrlForTopicResponse
    {
        /// <summary>
        /// The url to the resource
        /// </summary>
        public string Url { get; set; }
    }
}
