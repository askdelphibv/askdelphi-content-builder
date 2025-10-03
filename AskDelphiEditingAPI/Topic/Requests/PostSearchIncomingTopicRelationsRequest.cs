using AskDelphiEditingAPI.DTO.Topic.Models;

namespace AskDelphiEditingAPI.DTO.Topic.Requests
{
    public class PostSearchIncomingTopicRelationsRequest
    {
        /// <summary>
        /// Request with incoming topic relation criteria data
        /// </summary>
        public RequestIncomingTopicRelationCriteria Data { get; set; }
    }
}
