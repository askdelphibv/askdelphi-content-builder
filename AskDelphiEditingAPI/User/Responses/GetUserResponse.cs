using AskDelphiEditingAPI.DTO.User.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.User.Responses
{
    /// <summary>
    /// Response object containing user information
    /// </summary>
    public class GetUserResponse
    {
        /// <summary>
        /// User ID and user name
        /// </summary>
        public ResponseUserModel Data { get; set; }

    }
}