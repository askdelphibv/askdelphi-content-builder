using AskDelphiEditingAPI.DTO.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    /// <summary>
    /// List of tags to be added to a topic
    /// </summary>
    public class PostTopicTagRequest
    {
        public IEnumerable<ResponseTagModel> Tags { get; set; }
    }
}
