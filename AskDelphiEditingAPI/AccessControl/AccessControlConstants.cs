using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.AccessControl
{
    /// <summary>
    ///  Acl constants
    /// </summary>
    public static class AccessControlConstants
    {
        // when this acl is supplied, editing api is being accessed via an external (authenticated) source
        // user is assumed to be admin, where we do not check his access rights based on acl
        // Example: CMS backend
        public static Guid AuthenticatedAclId = new Guid("119AEC4A-1CA5-493F-B412-D77833C6CCC3");
    }
}
