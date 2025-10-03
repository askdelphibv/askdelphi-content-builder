using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class GetContentTopicPartsResponse
    {
        public string Part { get; set; }

        public GetContentTopicPartsResponse(string part)
        {
            Part = part;
        }
    }
}
