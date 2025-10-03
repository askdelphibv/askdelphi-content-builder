namespace AskDelphi.Content.API;

/// <summary>
/// May be registered to internal systems to help them persist state over sessions.
/// </summary>
public interface IPersistenceHelper
{
    /// <summary>
    /// Store value so it can be retrieved later with the same key. Future requests of GetText for this
    /// same key should return this text instead of any previosuly registered text for the key.
    /// </summary>
    Task StoreText(string key, string? value);

    /// <summary>
    /// Retrieves the last value stores for this key. If a value was never stored returns null.
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    Task<string?> GetText(string key);
}
