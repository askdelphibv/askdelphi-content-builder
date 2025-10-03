using AskDelphiEditingAPI.DTO.WorkflowDTOs.Responses;

namespace AskDelphi.Content.API;

public interface IWorkflowService
{
    /// <summary>
    /// Checks in the specified topic version as the default editing stage.
    /// </summary>
    /// <remarks>This method updates the specified topic version to be the default editing stage within the
    /// system.  Ensure that the provided <paramref name="context"/> has the necessary permissions to perform this
    /// operation.</remarks>
    /// <param name="context">The API context used to authenticate and execute the operation.</param>
    /// <param name="topicGuid">The unique identifier of the topic to check in.</param>
    /// <param name="topicVersionGuid">The unique identifier of the topic version to set as the default editing stage.</param>
    Task CheckInAsDefaultEditingStage(AskDelphiContentAPIContext context, Guid topicGuid, Guid topicVersionGuid);

    /// <summary>
    /// Checks out the default editing stage for the specified topic.
    /// </summary>
    /// <remarks>This method initiates the process of checking out the default editing stage for a topic,
    /// allowing modifications to be made. Ensure that the provided <paramref name="topicGuid"/> corresponds to an
    /// existing topic in the system.</remarks>
    /// <param name="context">The API context used to interact with the AskDelphi content system.</param>
    /// <param name="topicGuid">The unique identifier of the topic to check out.</param>
    /// <returns>A <see cref="Guid"/> representing the identifier of the checked-out editing stage.</returns>
    Task<Guid> CheckOutDefaultEditingStageForTopic(AskDelphiContentAPIContext context, Guid topicGuid);

    /// <summary>
    /// Retrieves the default editing stage ID for a project.
    /// </summary>
    /// <remarks>This method is intended to be used in scenarios where the default editing stage for a project
    /// needs to be identified. Ensure that the provided context is properly initialized before calling  this
    /// method.</remarks>
    /// <param name="context">The API context used to access the project data. Must not be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the unique identifier  of the
    /// default editing stage for the project.</returns>
    Task<Guid> GetDefaultEditingStageID(AskDelphiContentAPIContext context);
    
    /// <summary>
    /// Retrieves the workflow details for the specified workflow identifier.
    /// </summary>
    /// <remarks>Ensure that the provided <paramref name="context"/> is properly initialized and authenticated
    /// before calling this method. The method will return a detailed response object containing information about the
    /// workflow, or throw an exception if the workflow cannot be found.</remarks>
    /// <param name="context">The API context used to authenticate and execute the request.</param>
    /// <param name="workflowId">The unique identifier of the workflow to retrieve.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a  <see
    /// cref="GetWorkflowByIdResponse"/> object with the details of the requested workflow.</returns>
    Task<GetWorkflowByIdResponse> GetWorkflowById(AskDelphiContentAPIContext context, Guid workflowId);

    /// <summary>
    /// Retrieves the collection of workflows based on the specified API context's project.
    /// </summary>
    /// <param name="context">The API context containing the parameters and settings for the request. This cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a <see
    /// cref="PostSearchWorkflowsResponse"/> object with the retrieved workflows.</returns>
    Task<PostSearchWorkflowsResponse> GetWorkflows(AskDelphiContentAPIContext context);
}
