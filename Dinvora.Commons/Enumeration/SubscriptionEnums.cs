using System;
using System.Collections.Generic;
using System.Text;

namespace Dinvora.Commons.Enumeration
{
    public enum SubscriptionPlan
    {
        Starter = 0,
        Growth = 1,
        Pro = 2
    }

    public enum OrderStatus
    {
        New = 0,
        Accepted = 1,
        Preparing = 2,
        Ready = 3,
        Served = 4,
        Completed = 5,
        Cancelled = 6
    }

    public enum PaymentMethod
    {
        Cash = 0,
        PayAtCounter = 1,
        Online = 2
    }

    public enum PaymentStatus
    {
        Pending = 0,
        Paid = 1,
        Failed = 2,
        Refunded = 3
    }

    public enum CancellationReason
    {
        None = 0,
        RadiusExit = 1,
        Manual = 2,
        Timeout = 3
    }
}
