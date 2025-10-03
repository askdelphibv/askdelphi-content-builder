using AskDelphiEditingAPI.DTO.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    public class GetProjectEditorResponse
    {
        public IEnumerable<TopicTypeEditorDefinition> Editors { get; }
    }
}
