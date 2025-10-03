using AskDelphiEditingAPI.DTO.HomepageTopicDTO.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.HomepageTopicDTO.Responses
{
    /// <summary>
    /// Contains homepage topic tab descriptor information
    /// </summary>
    public class GetHomepageTopicTabDescriptorsResponse
    {
        /// <summary></summary>
        /// <summary>
        /// Contains descriptor information about homepage topic tabs
        /// </summary>
        public IEnumerable<ResponseHomepageTopicTabDescriptor> Data { get; set; }
    }
}
