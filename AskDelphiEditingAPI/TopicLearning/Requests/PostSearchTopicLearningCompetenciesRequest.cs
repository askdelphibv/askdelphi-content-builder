using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Requests
{
    public class PostSearchTopicLearningCompetenciesRequest
    {
        /// <summary>
        /// Search query, used to query path to competency node or competency level node
        /// </summary>
        public string Query { get; set; }
    }
}
