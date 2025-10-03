using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    /// <summary>
    /// Returns list of tags after deleting requested tags
    /// </summary>
    public class DeleteTopicTagResponse
    {
        public IEnumerable<Shared.ResponseTagModel> Tags { get; set; }
    }
}

