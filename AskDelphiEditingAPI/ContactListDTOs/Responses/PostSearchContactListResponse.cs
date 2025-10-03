using AskDelphiEditingAPI.DTO.ContactListDTOs.Models;
using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.ContactListDTOs.Responses
{
    /// <summary>
    /// Response object for searching contact list
    /// </summary>
    public class PostSearchContactListResponse
    {
        /// <summary>
        /// Collection of contact list entries
        /// </summary>
        public List<ResponseContactListSearchResult> Data { get; set; }
    }
}
