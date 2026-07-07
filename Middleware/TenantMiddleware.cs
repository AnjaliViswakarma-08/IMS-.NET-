using IMS.Data;
using IMS.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IMS.Middleware;

public sealed class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api/inventory"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Shop-Id", out var shopIdHeader) ||
            !int.TryParse(shopIdHeader, out var shopId))
        {
            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"success\":false,\"message\":\"X-Shop-Id header is required for inventory endpoints.\",\"errors\":[]}");
            return;
        }

        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"success\":false,\"message\":\"Authentication required.\",\"errors\":[]}");
            return;
        }

        var centralDb = context.RequestServices.GetRequiredService<AppDbContext>();

        var shop = await centralDb.Shops
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ShopId == shopId && s.Status == "Approved");

        if (shop is null)
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"success\":false,\"message\":\"Approved shop not found.\",\"errors\":[]}");
            return;
        }

        var isOwner = shop.OwnerId == userId;
        var isStaff = await centralDb.ShopStaff
            .AsNoTracking()
            .AnyAsync(ss => ss.ShopId == shopId && ss.UserId == userId && ss.Status == "Active");

        if (!isOwner && !isStaff)
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"success\":false,\"message\":\"You do not have access to this shop.\",\"errors\":[]}");
            return;
        }

        if (string.IsNullOrEmpty(shop.DatabaseName))
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync("{\"success\":false,\"message\":\"Shop database not configured.\",\"errors\":[]}");
            return;
        }

        var factory = context.RequestServices.GetRequiredService<TenantDbContextFactory>();
        var tenantContext = factory.CreateContext(shop.DatabaseName);

        // Populate scoped ShopContext
        var shopCtx = context.RequestServices.GetRequiredService<ShopContext>();
        shopCtx.ShopId = shopId;
        shopCtx.UserId = userId;
        shopCtx.IsOwner = isOwner;

        context.Items["TenantDbContext"] = tenantContext;

        try
        {
            await _next(context);
        }
        finally
        {
            await tenantContext.DisposeAsync();
        }
    }
}
