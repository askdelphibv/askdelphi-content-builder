using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Models
{
    /// <summary>
    /// Error information returns from ServiceCallResult
    /// </summary>
    public class ResponseTopicTagResultError
    {
        // http status code
        public int StatusCode { get; set; }

        // cause of tagging or untagging failure
        public string Message { get; set; }
    }
}
