using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace askdelphi_content_builder;

public class CommandLineOptions
{
    [Option('t', "tenant-id", Required = true, Default = null, HelpText = "Identifies the tenant.")]
    public Guid TenantId { get; set; }

    [Option('p', "project-id", Required = true, Default = null, HelpText = "Identify the project.")]
    public Guid ProjectId { get; set; }

    [Option('a', "acl-entry-id", Required = true, Default = null, HelpText = "Identify the ACL.")]
    public Guid AclEntryId { get; set; }

    [Option('c', "auth-portal-code", Required = false, Default = null, HelpText = "Authenticate using a portal code.")]
    public string? PortalCode { get; set; }

    [Option('k', "auth-api-key", Required = false, Default = null, HelpText = "Authenticate using an API key.")]
    public string? ApiKey { get; set; }

    [Option('s', "api-server", Required = false, Default = "https://edit.api.askdelphi.com", HelpText = "API server to use.")]
    public required string ApiServer { get; set; }

    [Option('u', "portal-server", Required = false, Default = "https://portal.askdelphi.com", HelpText = "Portal server to use.")]
    public required string PortalServer { get; set; }

    [Option('x', "claims-file", Required = false, Default = null, HelpText = "JSON file containing additional claims.")]
    public string? ClaimsFile { get; set; }
}
