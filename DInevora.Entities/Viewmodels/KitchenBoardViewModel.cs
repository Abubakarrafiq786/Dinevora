using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class KitchenBoardViewModel
    {
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public IReadOnlyList<KitchenOrderCardViewModel> New { get; set; } = Array.Empty<KitchenOrderCardViewModel>();
        public IReadOnlyList<KitchenOrderCardViewModel> Accepted { get; set; } = Array.Empty<KitchenOrderCardViewModel>();
        public IReadOnlyList<KitchenOrderCardViewModel> Preparing { get; set; } = Array.Empty<KitchenOrderCardViewModel>();
        public IReadOnlyList<KitchenOrderCardViewModel> Ready { get; set; } = Array.Empty<KitchenOrderCardViewModel>();
        public DateTime LoadedAt { get; set; } = DateTime.UtcNow;
    }
}
