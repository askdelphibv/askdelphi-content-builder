using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Response object containing hierarchy node description
    /// </summary>
    public class GetHierarchyNodeDescriptionResponse
    {
        /// <summary>
        /// Node description
        /// </summary>
        public string DescriptionHTML { get; set; }
    }
}
