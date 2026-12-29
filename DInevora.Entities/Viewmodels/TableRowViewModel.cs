using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class TableRowViewModel
    {
        public int Id { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public Guid QrToken { get; set; }
        public bool IsActive { get; set; }
        public string MenuUrl { get; set; } = string.Empty;
        public string QrImageUrl { get; set; } = string.Empty;
    }
}
