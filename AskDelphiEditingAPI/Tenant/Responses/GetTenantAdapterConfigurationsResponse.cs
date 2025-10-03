using AskDelphiEditingAPI.DTO.Tenant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Tenant.Responses
{
    /// <summary>
    /// Tenant adapter configuration response containing adapter configurations for external source topics
    /// </summary>
    public class GetTenantAdapterConfigurationsResponse
    {
        /// <summary>
        /// Adapter configuration collection
        /// </summary>
        public IEnumerable<ResponseAdapterConfiguration> Data { get; set; }


    }
}
