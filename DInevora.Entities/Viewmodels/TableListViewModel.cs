using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class TableListViewModel
    {
        public int RestaurantId { get; set; }
        public IReadOnlyList<TableRowViewModel> Tables { get; set; }
            = Array.Empty<TableRowViewModel>();
        public int MaxTables { get; set; }
        public int ActiveTableCount { get; set; }
        public bool CanAddMore => ActiveTableCount < MaxTables;
    }
}
