using AskDelphiEditingAPI.DTO.Tenant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Tenant.Responses
{
    /// <summary>
    /// Response object containg all projects that the user can access for specified tenant
    /// </summary>
    public class GetTenantProjectsForUserResponse
    {
        /// <summary>
        /// Project information
        /// </summary>
        public IEnumerable<ResponseTenantProjectForUser> Data { get; set; }


    }
}
