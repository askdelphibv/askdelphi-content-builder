using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class DeleteTopicRelationRequest
    {
        public Guid RelationTypeId { get; set; }
        public Guid SourceTopicId { get; set; }
        public Guid TargetTopicId { get; set; }
    }
}
