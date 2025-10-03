using AskDelphiEditingAPI.DTO.ExternalAdapter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.ExternalAdapter.Responses
{
    public class PostExternalAdapterContentFoldersResponse
    {
        public IEnumerable<ResponseExternalAdapterFolderDescriptor> Data { get; set; }
    }
}
