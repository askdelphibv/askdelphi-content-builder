using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class GetContentTopicPartResponse
    {
        public string Part { get; set; }

        public GetContentTopicPartResponse(string part)
        {
            Part = part;
        }
    }
}
