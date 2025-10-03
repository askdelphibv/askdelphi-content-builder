using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.ExternalSourceTopic.Responses
{
    public class PostCreateExternalSourceTopicResponse
    {
        public PostCreateExternalSourceTopicResponse(Guid source)
        {
            TopicId = source;
        }

        public Guid TopicId { get; set; }
    }
}
