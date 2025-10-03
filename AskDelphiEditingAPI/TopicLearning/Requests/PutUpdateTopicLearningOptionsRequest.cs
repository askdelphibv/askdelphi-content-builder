using AskDelphiEditingAPI.DTO.TopicLearning.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Requests
{
    public class PutUpdateTopicLearningOptionsRequest
    {
        /// <summary>
        /// Object containing information about topic learning quiz
        /// </summary>
        public RequestTopicLearningCompletionQuizModel Data { get; set; }
        /// <summary>
        /// Indicates whether users may add all items to the learning plan
        /// </summary>
        public bool SupportUserAddAll { get; set; }
    }
}
