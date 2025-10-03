using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class GetTopicTypeFilterListResponse
    {
        public IEnumerable<TopicTypeListFilterEntryDefinition> TopicTypes { get; set; }
    }
}
