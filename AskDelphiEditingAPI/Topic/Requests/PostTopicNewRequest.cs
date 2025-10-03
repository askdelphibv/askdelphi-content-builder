using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Requests
{
    public class PostTopicNewRequest
    {
        public string TopicTitle { get; set; }
        public Guid TopicTypeId { get; set; }
        public Guid? ParentTopicId { get; set; }
        public Guid? ParentTopicRelationTypeId { get; set; }
        public Guid PublicationId { get; set; }
    }
}
