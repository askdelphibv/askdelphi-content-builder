using AskDelphiEditingAPI.DTO.ExternalSourceTopic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.ExternalSourceTopic.Responses
{
    /// <summary>
    /// Response object, containing information about the success/failure of created topics
    /// </summary>
    public class PostCreateExternalSourceTopicResponseV2
    {
        public IEnumerable<ResponseExternalSourceTopicEntryResult> Data { get; set; }
    }
}
