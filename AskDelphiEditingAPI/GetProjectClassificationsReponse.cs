using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AskDelphiEditingAPI.DTO.Project;

namespace AskDelphiEditingAPI.DTO
{
    public class GetProjectClassificationsReponse
    {
        public IEnumerable<RoleBasedAccessControlTag> Classifications { get; set; }
    }
}
