using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.TopicLearning.Models
{
    /// <summary>
    /// Topic to CompetencyGroupNode selection parameters
    /// </summary>
    public class RequestTopicCompetencyGroupRelationSelection
    {
        /// <summary>
        /// Target competencyGroupNode id that a relation should be created to
        /// </summary>
        public Guid CompetencyGroupNodeId { get; set; }
    }
}
