using AskDelphiEditingAPI.DTO.TopicLearning.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Requests
{
    /// <summary>
    /// Request to Post SelectTopicCompetencyRelation, to create a tag relation between a topic and a node in the competency hierarchy representing a "Competency"
    /// </summary>
    public class PostSelectTopicCompetencyRelationRequest
    {
        /// <summary>
        /// Competency Topic to CompetencyNode selection parameters, including the target hierarchy node identifier
        /// </summary>
        public RequestTopicCompetencyRelationSelection Data { get; set; }
    }
}
