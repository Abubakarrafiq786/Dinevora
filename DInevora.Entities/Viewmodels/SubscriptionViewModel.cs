using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class SubscriptionViewModel
    {
        public string PlanName { get; set; } = string.Empty;
        public int PlanCode { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsExpired { get; set; }
        public int DaysRemaining { get; set; }
        public int MaxTables { get; set; }
        public int AllowedRadiusMeters { get; set; }
        public string? PaymentReference { get; set; }
    }
}
