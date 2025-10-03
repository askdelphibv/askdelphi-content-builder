namespace AskDelphi.Content.API.Data;

public class HierarchyNodeData
{
    /// <summary>
    /// Unique ID of the node
    /// </summary>
    public required Guid NodeId { get; set; }
    /// <summary>
    /// Title of the node
    /// </summary>
    public required string Title { get; set; }
    /// <summary>
    /// Description of the node
    /// </summary>
    public string? Description { get; set; }
}
