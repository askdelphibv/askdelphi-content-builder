using AskDelphi.Content.API.Services.Level0;
using AskDelphi.Content.API.Services.Level1;
using Microsoft.Extensions.DependencyInjection;

namespace AskDelphi.Content.API;

public static class AskDelphiEditingAPIExtensions
{
    /// <summary>
    /// Register all services offered by this module here.
    /// </summary>
    /// <param name="services"></param>
    public static void AddAskDelphiEditingAPI(this IServiceCollection services)
    {
        services.AddSingleton<IContentDesignService, ContentDesignService>();
        services.AddSingleton<IHierarchyService, HierarchyService>();
        services.AddSingleton<IHomepageService, HomepageService>();
        services.AddSingleton<ITopicService, TopicService>();
        services.AddSingleton<IWorkflowService, WorkflowService>();
    }
}
