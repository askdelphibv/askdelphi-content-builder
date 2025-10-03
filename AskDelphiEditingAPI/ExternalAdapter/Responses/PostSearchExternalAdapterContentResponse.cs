using AskDelphiEditingAPI.DTO.ExternalAdapter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.ExternalAdapter.Responses
{
    public class PostSearchExternalAdapterContentResponse
    {
        /// <summary>
        /// Topic total count, which matches search criteria
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// Continuation token
        /// </summary>
        public string ContinuationToken { get; set; }
        /// <summary>
        /// Topics collection
        /// </summary>
        public IEnumerable<ResponseExternalAdapterTopicDescriptor> Topics { get; set; }
    }
}
