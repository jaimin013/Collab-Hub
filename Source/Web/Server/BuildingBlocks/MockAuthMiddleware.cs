using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Shared.Kernel.BuildingBlocks.Auth.Constants;
using Shared.Kernel.DomainKernel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Web.Server.BuildingBlocks
{
    public class MockAuthMiddleware
    {
        private readonly RequestDelegate _next;
        public static Guid DummyUserId = Guid.Parse("6d39600e-1175-4309-9051-71f005d54406");
        public static Guid DummyTenantId = Guid.Parse("13488214-e5b1-40e1-88f1-56903f7e5015");

        public MockAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimConstants.UserIdClaimType, DummyUserId.ToString()),
                new Claim(ClaimConstants.UserNameClaimType, "Dev User"),
                new Claim(ClaimConstants.EmailClaimType, "dev@CollabHub.com"),
                new Claim(ClaimConstants.TenantIdClaimType, DummyTenantId.ToString()),
                new Claim(ClaimConstants.UserRoleInTenantClaimType, TenantRole.Admin.ToString()),
                new Claim(ClaimConstants.TenantPlanClaimType, SubscriptionPlanType.Professional.ToString())
            };

            var identity = new ClaimsIdentity(claims, "MockAuth");
            context.User = new ClaimsPrincipal(identity);

            await _next(context);
        }
    }
}
