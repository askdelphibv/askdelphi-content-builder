using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class PutUpdateExternalSourceTopicRequest
    {
        /// <summary>
        /// Adapter configuration id
        /// </summary>
        public string AdapterId { get; set; }

        /// <summary>
        /// Topic ID that the topic is known by on the external source content provider.
        /// </summary>
        public string ExternalSourceTopicID { get; set; }
    }
}
