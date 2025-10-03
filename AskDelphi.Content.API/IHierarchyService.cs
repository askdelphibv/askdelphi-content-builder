using AskDelphi.Content.API.Data;

namespace AskDelphi.Content.API;

/// <summary>
/// Service to interact with hierarchy data on the API.
/// </summary>
public interface IHierarchyService
{
    /// <summary>
    /// Retrieves a hierarchy node based on the specified path within the given hierarchy.
    /// </summary>
    /// <param name="context">The API context used to interact with the hierarchy data. Cannot be <see langword="null"/>.</param>
    /// <param name="hierarchyTitle">The hierarchy in which the node is located.</param>
    /// <param name="path">The path identifying the node within the hierarchy. The path must not be null or empty.</param>
    /// <param name="addIfMissing">A value indicating whether to create the node if it does not exist.  <see langword="true"/> to add the node if
    /// missing; otherwise, <see langword="false"/>.</param>
    /// <returns>A task that represents the asynchronous operation. The task result is a tuple containing the possibly updated hierarchy (<see
    /// cref="TopicVersionIdentifier"/>) and the requested node (<see cref="HierarchyNodeData"/>).</returns>
    Task<(TopicVersionIdentifier hierarchy, HierarchyNodeData node)> EnsureHierarchyNode(AskDelphiContentAPIContext context, string hierarchyTitle, string path, bool addIfMissing);
}
