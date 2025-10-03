namespace AskDelphi.Content.API.Data;

public class TopicVersionIdentifier : ITopicVersion
{
    /// <inheritdoc/>
    public Guid TopicGuid { get; set; } = Guid.Empty;

    /// <inheritdoc/>
    public Guid TopicVersionGuid {  get; set; } = Guid.Empty;

    /// <inheritdoc/>
    public Guid TopicTypeGuid {  get; set; } = Guid.Empty;

    /// <summary>
    /// The title of the hierarchy topic.
    /// </summary>
    public string TopicTitle { get; set; } = string.Empty;
}
