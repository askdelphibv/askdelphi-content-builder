using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Tenant.Models
{
    /// <summary>
    /// External topic source adapter configuration
    /// </summary>
    public class ResponseAdapterConfiguration
    {
        /// <summary>
        /// External storage container name
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// External storage container SAS URI
        /// </summary>
        public string Url { get; set; }
    }
}
