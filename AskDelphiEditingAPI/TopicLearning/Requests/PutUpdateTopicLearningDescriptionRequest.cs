using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Requests
{
    /// <summary>
    /// Update request for topic learning description
    /// </summary>
    public class PutUpdateTopicLearningDescriptionRequest
    {
        /// <summary>
        /// The description of topic learning in html format
        /// </summary>
        public string DescriptionHTML { get; set; }
    }
}
