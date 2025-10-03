namespace AskDelphi.Content.API;

/// <summary>
/// Context for invoking requests to the AskDelphi API with.
/// </summary>
/// <param name="authenticationSource">Authentication source that is to be used</param>
/// <param name="tenanId">Tenant ID of the AksDelphi tenant to make requests for</param>
/// <param name="projectId">Project ID used to make requests in</param>
/// <param name="aclEntryId"></param>
public class AskDelphiContentAPIContext(
    IAuthenticationSource authenticationSource,
    Guid tenanId,
    Guid projectId,
    Guid aclEntryId)
{
    /// <summary>
    /// Used to authenticate with the API service.
    /// </summary>
    public IAuthenticationSource AuthenticationSource => authenticationSource;

    /// <summary>
    /// Optional persistence helper. If set may help some modules persist state over
    /// sessions.
    /// </summary>
    public IPersistenceHelper? PersistenceHelper { get; set; }

    /// <summary>
    /// URI of the API server
    /// </summary>
    public Uri ApiServer = new Uri("https://edit.api.askdelphi.com");

    /// <summary>
    /// URI of the portal service that's responsible for converting authentication
    /// codes into tokens.
    /// </summary>
    public Uri PortalServer = new Uri("https://portal.askdelphi.com");

    /// <summary>
    /// The AksDelphi tenant for which a request is placed.
    /// </summary>
    public Guid TenantId => tenanId;

    /// <summary>
    /// The AksDelphi project for which a request is placed. For some requests this may be en empty guid.
    /// </summary>
    public Guid ProjectId => projectId;

    /// <summary>
    /// The ACL that is used to execute the request.
    /// </summary>
    public Guid AclEntryId => aclEntryId;
}
