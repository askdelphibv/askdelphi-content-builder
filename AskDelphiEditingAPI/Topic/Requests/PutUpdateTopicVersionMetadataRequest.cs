using System.Collections.Generic;
using KeyValuePair = AskDelphiEditingAPI.DTO.Shared.KeyValuePair;

namespace AskDelphiEditingAPI.DTO.Topic.Requests
{
    /// <summary>
    /// Request object containing metadata values
    /// </summary>
    public class PutUpdateTopicVersionMetadataRequest
    {
        /// <summary>
        /// Metadata values
        /// </summary>
        public IEnumerable<KeyValuePair> Data { get; set; }
    }
}
