using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class MenuCategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public IReadOnlyList<MenuItemViewModel> Items { get; set; }
            = Array.Empty<MenuItemViewModel>();
    }
}
