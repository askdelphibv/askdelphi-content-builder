using AskDelphiEditingAPI.DTO.TopicLearning.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Requests
{
    /// <summary>
    /// Request to Post SelectTopicCompetencyGroupRelation, to create a tag relation between a topic and a node in the competency hierarchy representing a "CompetencyGroup"
    /// </summary>
    public class PostSelectTopicCompetencyGroupRelationRequest
    {
        /// <summary>
        /// CompetencyGroup node selection params
        /// </summary>
        public RequestTopicCompetencyGroupRelationSelection Data { get; set; }
    }
}
