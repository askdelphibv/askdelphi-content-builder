using AskDelphiEditingAPI.DTO.Topic.Models;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Response object for incoming topic relations
    /// </summary>
    public class PostSearchIncomingTopicRelationsResponse
    {
        /// <summary>
        /// Incoming topic relation information
        /// </summary>
        public PagedResult<ResponseIncomingTopicRelationSearchResult> Data { get; set; }
    }
}
