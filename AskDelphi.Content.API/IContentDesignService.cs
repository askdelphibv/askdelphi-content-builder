using AskDelphi.Content.API.Data;

namespace AskDelphi.Content.API;

public interface IContentDesignService
{
    /// <summary>
    /// Retrieves the content design associated with the specified API context.
    /// </summary>
    /// <remarks>This method performs an asynchronous operation to fetch the content design. Ensure the
    /// context provided is valid  and corresponds to an existing content design.</remarks>
    /// <param name="context">The API context used to identify and fetch the content design. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="ContentDesign"/>
    /// object  associated with the provided context.</returns>
    Task<ContentDesign> FetchContentDesign(AskDelphiContentAPIContext context);

    /// <summary>
    /// Retrieves the content design from the specified API context without using caching.
    /// </summary>
    /// <remarks>This method always fetches the content design directly from the API, bypassing any caching
    /// mechanisms.  It is recommended to use this method only when the most up-to-date content is required.</remarks>
    /// <param name="context">The API context used to fetch the content design. This parameter cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="ContentDesign"/>
    /// object retrieved from the API.</returns>
    Task<ContentDesign> FetchContentDesignUncached(AskDelphiContentAPIContext context);
}
