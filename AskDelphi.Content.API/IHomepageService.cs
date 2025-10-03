using AskDelphi.Content.API.Data;
using AskDelphiEditingAPI.DTO.HomepageTopicDTO.Requests;

namespace AskDelphi.Content.API;

public interface IHomepageService
{
    /// <summary>
    /// Homepages are special topics that are not composed of parts. Homepages are tabbed, and each tab has its own content backed
    /// in the data model by another homepage topic. To store the content of the tabs, this method is used.
    /// </summary>
    /// <param name="context">
    /// Context for invoking requests to the AskDelphi API, including authentication, tenant, project, and ACL information.
    /// </param>
    /// <param name="createdTopicId">
    /// Identifier for the homepage topic version to which the tab content will be stored. Includes topic, version, and type GUIDs.
    /// </param>
    /// <param name="request">
    /// Contains the updated tab content information, including layout and columns for the homepage tab.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>
    Task StoreHomepageTabContent(AskDelphiContentAPIContext context, TopicVersionIdentifier createdTopicId, PostStoreHomepageTabContentRequest request);
}
