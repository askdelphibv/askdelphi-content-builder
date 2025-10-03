using AskDelphiEditingAPI.DTO.Project.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.Topic.Responses
{
    public class GetViewModelForTopicTypeChangeResponse
    {
        /// <summary>
        /// Collection of topic types with matching namespace from specified topic
        /// </summary>
        public List<ResponseTopicTypeDescriptor> TopicTypesWithMatchingNamespaces { get; set; }
    }

}