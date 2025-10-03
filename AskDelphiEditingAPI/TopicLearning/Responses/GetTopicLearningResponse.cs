using AskDelphiEditingAPI.DTO.TopicLearning.Models;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Responses
{
    /// <summary>
    /// Response containing information about the topic learning
    /// </summary>
    public class GetTopicLearningResponse
    {
        /// <summary>
        /// Topic learning model
        /// </summary>
        public ResponseTopicLearningModel Data { get; set; }
    }
}
