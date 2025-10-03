using AskDelphiEditingAPI.DTO.HomepageTopicDTO.Models;

namespace AskDelphiEditingAPI.DTO.HomepageTopicDTO.Responses
{
    /// <summary>
    /// Contains configuration and details of requested homepage tab
    /// </summary>
    public class GetHomepageTabContentResponse
    {
        /// <summary>
        /// Contains groups and columns, defined by user for a homepage tab
        /// </summary>
        public ResponseHomepageTabContentModel Data { get; set; }
    }
}
