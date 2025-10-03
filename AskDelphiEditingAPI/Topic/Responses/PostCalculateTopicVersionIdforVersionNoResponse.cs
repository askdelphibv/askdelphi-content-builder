using System;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Repsonse with topic version id
    /// </summary>
    public class PostCalculateTopicVersionIdforVersionNoResponse
    {
        public PostCalculateTopicVersionIdforVersionNoResponse(Guid topicVersionId)
        {
            TopicVersionId = topicVersionId;
        }

        /// <summary>
        /// Unique id of the topic version
        /// </summary>
        public Guid TopicVersionId { get; set; }
    }
}
