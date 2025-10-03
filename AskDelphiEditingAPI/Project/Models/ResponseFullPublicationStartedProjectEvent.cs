using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Project.Models
{
    /// <summary>
    /// Event for logging full publication 
    /// </summary>
    public class ResponseFullPublicationStartedProjectEvent : ResponseProjectEventLogTypeBase
    {
        /// <summary>
        /// Id of the publication
        /// </summary>
        public Guid PublicationGuid { get; set; }
        /// <summary>
        /// Publication title
        /// </summary>
        public string Title { get; set; }
    }
}
