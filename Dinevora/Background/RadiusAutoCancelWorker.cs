using Dineovra.DataAccess.Interface;
using Dinvora.Commons.Enumeration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dinvora.Commons.Background
{
    public class RadiusAutoCancelWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RadiusAutoCancelWorker> _logger;
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(5);
        private const int GraceSeconds = 30;

        public RadiusAutoCancelWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<RadiusAutoCancelWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                    var cutoff = DateTime.UtcNow.AddSeconds(-GraceSeconds);
                    var staleSessions = await uow.GuestSessions
                        .GetStaleOutsideSessionsAsync(cutoff);

                    if (staleSessions.Count > 0)
                    {
                        var sessionIds = staleSessions.Select(s => s.Id).ToHashSet();

                        var activeOrders = await uow.Orders.FindAsync(o =>
                            sessionIds.Contains(o.GuestSessionId) &&
                            (o.Status == OrderStatus.New ||
                             o.Status == OrderStatus.Accepted));

                        foreach (var order in activeOrders)
                        {
                            order.Status = OrderStatus.Cancelled;
                            order.CancellationReason = CancellationReason.RadiusExit;
                            order.UpdatedAt = DateTime.UtcNow;
                            uow.Orders.Update(order);
                            _logger.LogInformation(
                                "Order {OrderNumber} auto-cancelled (radius exit).",
                                order.OrderNumber);
                        }

                        await uow.SaveChangesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "RadiusAutoCancelWorker error.");
                }

                await Task.Delay(Interval, stoppingToken);
            }
        }
    }
}
