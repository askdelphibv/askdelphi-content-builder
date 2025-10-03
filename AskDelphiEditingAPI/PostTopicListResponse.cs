using AskDelphiEditingAPI.DTO.Project;
using AskDelphiEditingAPI.DTO.Topic.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class PostTopicListResponse
    {
        public PagedResult<TopicListEntryIdentifier> TopicList { get; set; }
    }
}
