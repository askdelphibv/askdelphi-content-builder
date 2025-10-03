using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Topic.Requests
{
    public class PostTopicPublishRequest
    {
        /// <summary>
        /// Publication ID
        /// </summary>
        public Guid PublicationId { get; set; }
    }
}