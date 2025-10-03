using AskDelphi.Content.API;
using AskDelphi.Content.API.Authentication;
using AskDelphi.Content.API.Services;
using askdelphi_content_builder;
using askdelphi_content_builder.ProgramSteps;
using CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using IHost host = await BuildApplication();

await Parser.Default.ParseArguments<CommandLineOptions>(args).WithParsedAsync(async options =>
{
    App app = host.Services.GetRequiredService<App>();

    IAuthenticationSource authenticationSource = await app.BuildAuthenticationSource(host, options);
    AskDelphiContentAPIContext apiContext = await app.BuildContentAPIContext(host, options, authenticationSource);

    await app.Run(apiContext);
});

await host.StopAsync();

async Task<IHost> BuildApplication()
{
    HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

    builder.Services.AddMemoryCache();
    builder.Services.AddLogging();

    builder.Services.AddAskDelphiEditingAPI();
    builder.Services.AddSingleton<IPersistenceHelper, DefaultPersistenceHelper>();

    builder.Services.AddSingleton<App>();

    builder.Services.AddSingleton<PortalCodeAuthenticationSource>();
    builder.Services.AddSingleton<ApiKeyAuthenticationSource>();

    // The program(s) to be executed, in step-order
    builder.Services.AddSingleton<IProgramStep<ProgramState>, LoadMasterData>();
    builder.Services.AddSingleton<IProgramStep<ProgramState>, WorkflowOperations>();
    builder.Services.AddSingleton<IProgramStep<ProgramState>, CreateHierarchyNodesForTags>();
    builder.Services.AddSingleton<IProgramStep<ProgramState>, CreateDigitaleCoachProcessesSample>();
    builder.Services.AddSingleton<IProgramStep<ProgramState>, CreateDigitaleCoachHomepageSample>();

    await Task.CompletedTask;

    return builder.Build();
}

