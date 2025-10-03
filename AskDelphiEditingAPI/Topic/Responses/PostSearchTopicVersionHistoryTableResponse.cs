using AskDelphiEditingAPI.DTO.Topic.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    public class PostSearchTopicVersionHistoryTableResponse
    {
        /// <summary>
        /// Topic version table entries
        /// </summary>
        public List<ResponseTopicVersionHistoryTableModel> Data { get; set; }
    }
}
