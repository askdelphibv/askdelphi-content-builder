using AskDelphi.Content.API;
using AskDelphi.Content.API.Authentication;
using askdelphi_content_builder.ProgramSteps;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder;

public class App(ILogger<App> logger, IEnumerable<IProgramStep<ProgramState>> steps)
{
    private static Uri ApiServer = new Uri("https://edit.api.askdelphi.com");
    private static Uri PortalServer = new Uri("https://portal.askdelphi.com");

    /// <summary>
    /// Will build a pre-authenticated authentication source based on the command line options.
    /// </summary>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    internal async Task<IAuthenticationSource> BuildAuthenticationSource(IHost host, CommandLineOptions options)
    {
        IAuthenticationSource authenticationSource;
        if (options.PortalCode != null)
        {
            PortalCodeAuthenticationSource authSource = host.Services.GetRequiredService<PortalCodeAuthenticationSource>();
            await authSource.Authenticate(options.ApiServer, options.PortalServer, options.PortalCode);
            authenticationSource = authSource;
        }
        else if (options.ApiKey != null)
        {
            ApiKeyAuthenticationSource authSource = host.Services.GetRequiredService<ApiKeyAuthenticationSource>();
            Dictionary<string, string> claims = ReadClaimsFromFile(options.ClaimsFile);
            await authSource.Authenticate(options.ApiServer, options.ApiKey, claims);
            authenticationSource = authSource;
        }
        else
        {
            throw new InvalidOperationException("Use either a portal code or API key to authenticate.");
        }

        return await Task.FromResult(authenticationSource);
    }

    private Dictionary<string, string> ReadClaimsFromFile(string? claimsFile)
    {
        Dictionary<string, string> claims = [];
        if (claimsFile != null)
        {
            if (!File.Exists(claimsFile))
                throw new FileNotFoundException("Claims file not found", claimsFile);

            var json = File.ReadAllText(claimsFile);
            claims = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
        }
        return claims;
    }

    internal async Task<AskDelphiContentAPIContext> BuildContentAPIContext(IHost host, CommandLineOptions options, IAuthenticationSource authenticationSource)
    {
        return await Task.FromResult(new AskDelphiContentAPIContext(
            authenticationSource: authenticationSource,
            tenanId: options.TenantId,
            projectId: options.ProjectId,
            aclEntryId: options.AclEntryId
            )
        {
            PersistenceHelper = host.Services.GetRequiredService<IPersistenceHelper>(),
            ApiServer = new Uri(options.ApiServer),
            PortalServer = new Uri(options.PortalServer)
        });
    }

    public async Task Run(AskDelphiContentAPIContext context)
    {
        ProgramState state = new();
        foreach (var step in steps)
        {
            logger.LogInformation("Running step {Step}", step.GetType().Name);
            state = await step.Run(context, state);
        }
        logger.LogInformation("All steps were run");
    }
}
