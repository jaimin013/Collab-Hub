using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Features.Modules;
using Modules.Channels.Web.Server;
using Modules.LandingPages.Server;
using Modules.Subscriptions.Web.Server;
using Modules.TenantIdentity.Web.Server;
using Web.Server.BuildingBlocks;
using Modules.Subscriptions.Features;
using Modules.TenantIdentity.Features;
using Shared.Features;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System;
using Modules.TenantIdentity.Features.Infrastructure.EFCore;
using Modules.Channels.Features.Infrastructure.EFCore;
using Modules.Subscriptions.Features.Infrastructure.EFCore;

namespace Web.Server
{
    public class Startup
    {
        public IWebHostEnvironment WebHostEnvironment { get; }
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            Configuration = configuration;
            WebHostEnvironment = webHostEnvironment;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddRazorPages();
            services.AddServerSideBlazor();

            services.AddSharedFeatures();
            services.AddBuildingBlocks();

            services.AddModule<ChannelsModuleStartup>(Configuration);
            services.AddModule<LandingPagesModuleStartup>(Configuration);
            services.AddModule<SubscriptionsModule, SubscriptionsModuleStartup>(Configuration);
            services.AddModule<TenantIdentityModule, TenantIdentityModuleStartup>(Configuration);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var identityContext = services.GetRequiredService<TenantIdentityDbContext>();
                    // identityContext.Database.Migrate(); // We use the SQL script for this one

                    var channelsContext = services.GetRequiredService<ChannelsDbContext>();
                    channelsContext.Database.EnsureCreated();

                    var subscriptionsContext = services.GetRequiredService<SubscriptionsDbContext>();
                    subscriptionsContext.Database.EnsureCreated();
                }
                catch (Exception ex)
                {
                    // Log or handle error
                }
            }

            app.UseHsts();
            app.UseHttpsRedirection();
            app.UseBlazorFrameworkFiles();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseMiddleware<Web.Server.BuildingBlocks.MockAuthMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSharedFeaturesMiddleware(env);
            app.UseBuildingBlocks();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/api/user", async context =>
                {
                    var claims = context.User.Claims.Select(c => new { type = c.Type, value = c.Value }).ToList();
                    await context.Response.WriteAsJsonAsync(new { Claims = claims });
                });

                endpoints.MapControllers();
                endpoints.MapRazorPages();
                endpoints.MapBlazorHub();

                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
