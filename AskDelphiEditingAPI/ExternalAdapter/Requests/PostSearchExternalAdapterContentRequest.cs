using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.ExternalAdapter.Requests
{
    public class PostSearchExternalAdapterContentRequest
    {
        public string FolderId { get; set; }
        public string Query { get; set; }
        public string[] TopicTypes { get; set; }
    }
}
