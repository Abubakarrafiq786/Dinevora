using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class AlertViewModel
    {
        public string Type { get; set; } = "info"; // info, success, warning, danger
        public string Message { get; set; } = string.Empty;
    }
}
