using AskDelphiEditingAPI.DTO.HomepageTopicDTO.Models;

namespace AskDelphiEditingAPI.DTO.HomepageTopicDTO.Requests
{
    /// <summary>
    /// Contains updated tab content information
    /// </summary>
    public class PostStoreHomepageTabContentRequest
    {
        /// <summary>
        /// Tab content information
        /// </summary>
        public RequestHomepageTabContentUpdateModel Data { get; set; }
    }
}
