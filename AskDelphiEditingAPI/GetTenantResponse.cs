using AskDelphiEditingAPI.DTO.Tenant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    /// <summary>
    /// Contains tenant identifier
    /// </summary>
    public class GetTenantResponse
    {
        /// <summary>
        /// Contains information that uniquely identifies a tenant
        /// </summary>
        public ResponseTenantIdentifier TenantIdentifier { get; set; }


    }
}
