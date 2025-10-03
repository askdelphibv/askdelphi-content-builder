namespace AskDelphi.Content.API;

/// <summary>
/// Interface for sources that can provide authentication tokens to access the AskDelphi API.
/// </summary>
public interface IAuthenticationSource
{
    /// <summary>
    /// Returns the name of this source.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Returns the bearer tokens to be used on the next request.
    /// </summary>
    /// <remarks>
    /// This API does not allow requesting refresh, nor does it require this. The source should refresh tokens it returns before they expite and tokens should notbe cached but requested on the fly when they are needed.
    /// </remarks>
    Task<string> GetToken(AskDelphiContentAPIContext context);
}