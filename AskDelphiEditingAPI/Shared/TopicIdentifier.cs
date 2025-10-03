using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Shared
{
    /// <summary>
    /// 
    /// </summary>
    public class TopicIdentifier
    {
        public Guid TenantId { get; set; }
        public Guid ProjectId { get; set; }
        public Guid TopicId { get; set; }
    }
}
