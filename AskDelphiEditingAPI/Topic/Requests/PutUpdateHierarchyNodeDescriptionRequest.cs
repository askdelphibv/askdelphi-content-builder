using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Requests
{
    /// <summary>
    /// Contains information required to update hierarchy node description
    /// </summary>
    public class PutUpdateHierarchyNodeDescriptionRequest
    {
        /// <summary>
        /// Target node id
        /// </summary>
        public string HierarchyNodeId { get; set; }
        /// <summary>
        /// New description of the node
        /// </summary>
        public string DescriptionHTML { get; set; }
    }
}
