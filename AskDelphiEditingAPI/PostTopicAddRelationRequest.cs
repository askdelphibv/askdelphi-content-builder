using AskDelphiEditingAPI.DTO.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class PostTopicAddRelationRequest
    {
        public Guid RelationTypeId { get; set; }
        public Guid SourceTopicId { get; set; }
        public List<Guid> TargetTopicIds { get; set; }
    }
}
