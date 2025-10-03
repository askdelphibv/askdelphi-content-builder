using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class GetBuildNumberResponse
    {
        public string BuildNumber { get; set; }

        public GetBuildNumberResponse(string buildNumber)
        {
            BuildNumber = buildNumber;
        }
    }
}
