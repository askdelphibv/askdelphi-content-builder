using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class TopicMetadataDTO
    {
        public TopicMetadataDTOData Data { get; set; }
    }

    public class TopicMetadataDTOData
    {
        /// <summary>
        /// The topic title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// The title markup.
        /// </summary>
        public string TitleMarkup { get; set; }

        /// <summary>
        /// The Key for current topic type of this topic, uniquely identifying the topic type in the project's content design.
        /// </summary>
        public Guid TopicTypeKey { get; set; }

        /// <summary>
        /// The title of the topic type, which is also an internal key.
        /// </summary>
        public string TopicTypeTitle { get; set; }

        /// <summary>
        /// True if and only if the topic is externally sourced via a content adapter.
        /// </summary>
        public bool IsExternal { get; set; } = false;

        /// <summary>
        /// The external adapter's ID for this topic.
        /// </summary>
        public string ExternalAdapterID { get; set; }

        /// <summary>
        /// Dictionary of key value pairs describing the contents of all custom properties registered on this topic version.
        /// </summary>
        public Dictionary<string, string> CustomProperties { get; set; } = [];

        /// <summary>
        /// Local addition, try to check if the content is deleted.
        /// </summary>
        public bool IsDeleted { get; set; } = false;
    }
}
