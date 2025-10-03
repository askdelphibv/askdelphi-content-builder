using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    public class PostTopicNewResponse
    {
        public PostTopicNewResponse()
        {
        }
        public PostTopicNewResponse(Guid responseTopicId, Guid responseTopicVersionKey)
        {
            TopicId = responseTopicId;
            TopicVersionKey = responseTopicVersionKey;
        }

        public Guid TopicId { get; set; }
        public Guid TopicVersionKey { get; set; }
    }
}
