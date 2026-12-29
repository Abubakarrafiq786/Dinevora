using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class OrderListViewModel
    {
        public PagedResultViewModel<OrderRowViewModel> Paged { get; set; } = new();
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? StatusFilter { get; set; }
    }
}
