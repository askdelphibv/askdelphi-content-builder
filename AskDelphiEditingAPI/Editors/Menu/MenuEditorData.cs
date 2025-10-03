using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.Editors.Menu
{
    /// <summary>
    /// Menu editor data
    /// </summary>
    public class MenuEditorData
    {
        public MenuEditorData()
        {
            MenuGroups = new List<MenuGroup>();
            AdditionalHeaderMenuItems = new List<AdditionalHeaderMenuItem>();
        }
        /// <summary>
        /// Collection of grouped menu items
        /// </summary>
        public List<MenuGroup> MenuGroups { get; set; }
        /// <summary>
        /// Collection of menu items for nav header
        /// </summary>
        public List<AdditionalHeaderMenuItem> AdditionalHeaderMenuItems { get; set; }
    }
}
