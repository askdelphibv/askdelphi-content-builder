using AskDelphiEditingAPI.DTO.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    /// <summary>
    /// List of tags to be deleted
    /// </summary>
    public class DeleteTopicTagRequest
    {
        public IEnumerable<ResponseTagModel> Tags { get; set; }
    }
}
