using AskDelphiEditingAPI.DTO.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    /// <summary>
    /// Returns a list of all tags for a topic
    /// </summary>
    public class GetTopicTagsResponse
    {
        public GetTopicTagsResponse() { }

        public IEnumerable<ResponseTagModel> Tags { get; set; }
    }
}
