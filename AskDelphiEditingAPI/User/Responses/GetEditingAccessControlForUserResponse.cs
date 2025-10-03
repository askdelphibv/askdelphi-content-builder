using AskDelphiEditingAPI.DTO.User.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.User.Responses
{
    public class GetEditingAccessControlForUserResponse
    {
        /// <summary>
        /// Access control entries
        /// </summary>
        public List<ResponseAccessControlModel> Data { get; set; }
    }
}
