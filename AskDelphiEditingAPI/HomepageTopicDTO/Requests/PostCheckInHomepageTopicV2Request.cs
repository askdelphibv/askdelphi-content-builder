using AskDelphiEditingAPI.DTO.Topic.Models;

namespace AskDelphiEditingAPI.DTO.HomepageTopicDTO.Requests
{
    /// <summary>
    /// Contains request object for checking-in a homepage topic
    /// </summary>
    public class PostCheckInHomepageTopicV2Request
    {
        /// <summary>
        /// Additional workflow actions
        /// </summary>
        public RequestTopicWorkflowActionModel WorkflowActionParameters { get; set; }
    }
}
