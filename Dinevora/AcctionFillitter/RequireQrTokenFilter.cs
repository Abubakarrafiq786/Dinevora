using Dineovra.DataAccess.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dinvora.Commons.Fillitter
{
    public class RequireQrTokenFilter : IAsyncActionFilter
    {
        private readonly IUnitOfWork _uow;
        public RequireQrTokenFilter(IUnitOfWork uow) => _uow = uow;

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var tokenStr = context.RouteData.Values["token"]?.ToString()
                           ?? context.HttpContext.Request.Query["token"].ToString();

            if (!Guid.TryParse(tokenStr, out var token))
            {
                context.Result = new NotFoundResult();
                return;
            }

            var table = await _uow.RestaurantTables
                .GetWithRestaurantAndSubscriptionAsync(token);

            if (table?.Restaurant == null || !table.Restaurant.IsActive)
            {
                context.Result = new NotFoundResult();
                return;
            }

            if (table.Restaurant.Subscription == null ||
                !table.Restaurant.Subscription.IsCurrentlyActive)
            {
                context.Result = new StatusCodeResult(StatusCodes.Status402PaymentRequired);
                return;
            }

            context.HttpContext.Items["Restaurant"] = table.Restaurant;
            context.HttpContext.Items["Table"] = table;
            await next();
        }
    }
}
