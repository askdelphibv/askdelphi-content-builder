using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class GetReleaseBranchResponse
    {
        public string ReleaseBranch { get; set; }

        public GetReleaseBranchResponse(string releaseBranch)
        {
            ReleaseBranch = releaseBranch;
        }
    }
}
