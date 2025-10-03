using AskDelphiEditingAPI.DTO.ContactListDTOs.Models;

namespace AskDelphiEditingAPI.DTO.ContactListDTOs.Responses
{
    /// <summary>
    /// Response with contact list model
    /// </summary>
    public class GetContactListByIdResponse
    {
        /// <summary>
        /// Contact list model
        /// </summary>
        public ResponseContactListModel Data { get; set; }
    }
}
