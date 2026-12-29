using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class UpdateOrderStatusViewModel
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public int NewStatus { get; set; }
    }
}
