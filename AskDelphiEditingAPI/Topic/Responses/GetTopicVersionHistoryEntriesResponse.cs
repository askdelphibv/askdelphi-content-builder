using AskDelphiEditingAPI.DTO.Topic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    /// <summary>
    /// Response object containg topic version history entries
    /// </summary>
    public class GetTopicVersionHistoryEntriesResponse
    {
        /// <summary>
        /// Topic version history entries
        /// </summary>
        public IEnumerable<ResponseTopicVersionHistoryModel> Data { get; set; }
    }
}
