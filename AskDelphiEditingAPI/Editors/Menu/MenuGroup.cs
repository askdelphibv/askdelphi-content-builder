using System.Collections.Generic;

namespace AskDelphiEditingAPI.DTO.Editors.Menu
{
    /// <summary>
    /// Represents a grouped menu items
    /// </summary>
    public class MenuGroup
    {
        public MenuGroup()
        {
            Items = new List<MenuGroupTarget>();
        }
        /// <summary>
        /// Group name for the menu items
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Menu items of this group, targeting supported topics
        /// </summary>
        public List<MenuGroupTarget> Items { get; set; }
    }
}
