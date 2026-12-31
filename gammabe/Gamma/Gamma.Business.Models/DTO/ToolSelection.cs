using System;
using System.Collections.Generic;
using System.Text;
using Gamma.Data.Entities;

namespace Gamma.Business.Models.DTO
{
    public class ToolSelection
    {
        public ToolSelection()
        {
            SelectedTools = new List<ToolItem>();
        }

        public ToolCategory Category { get; set; }

        public List<ToolItem> SelectedTools { get; }
    }
}
