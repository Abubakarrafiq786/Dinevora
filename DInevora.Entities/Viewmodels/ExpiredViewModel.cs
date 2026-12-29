using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class ExpiredViewModel
    {
        public string RestaurantName { get; set; } = string.Empty;
        public DateTime? EndDate { get; set; }
        public string Message { get; set; } = "Your subscription has expired.";
    }
}
