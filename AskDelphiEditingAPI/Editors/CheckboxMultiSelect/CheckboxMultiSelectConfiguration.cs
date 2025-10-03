using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO.Editors.CheckboxMultiSelect
{
    /// <summary>w
    /// Contains configuration for checkbox multi select editor
    /// </summary>
    public class CheckboxMultiSelectConfiguration
    {
        /// <summary>
        /// Checkbox options with labels and values
        /// </summary>
        public List<CheckboxMultiSelectEntryDefinition> Options { get; set; }
    }
}
