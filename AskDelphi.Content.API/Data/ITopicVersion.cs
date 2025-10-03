namespace AskDelphi.Content.API.Data;

public interface ITopicVersion
{
    Guid TopicGuid { get; set; }
    Guid TopicVersionGuid { get; set; }
    Guid TopicTypeGuid { get; set; }
}
