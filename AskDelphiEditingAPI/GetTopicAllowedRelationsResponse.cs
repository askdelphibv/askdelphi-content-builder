
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class GetTopicAllowedRelationsResponse
    {
        public IEnumerable<Shared.TopicAllowedRelation> TopicAllowedRelations { get; set; }


    }
}
