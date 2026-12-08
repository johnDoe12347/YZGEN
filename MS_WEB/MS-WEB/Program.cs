using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using MS_WEB.Areas.Identity;
using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using NLog;
using NLog.Web;
using MudBlazor.Services;
using System.Text;
using MS_WEB.Data.Cts;
using MS_WEB.Data.Link;

namespace MS_WEB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
            logger.Debug("init main");

            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                var builder = WebApplication.CreateBuilder(args);
                builder.Logging.ClearProviders();
                builder.Host.UseNLog();

                // Add services to the container.
                var connectionString = builder.Configuration.GetConnectionString("Application") ?? throw new InvalidOperationException("Connection string 'Application' not found.");
                builder.Services.AddDbContext<AomiMsContext>(options =>
                    options.UseSqlServer(connectionString)
                        .EnableSensitiveDataLogging()
                        , ServiceLifetime.Transient);
                builder.Services.AddDbContextFactory<AomiMsContext>(options =>
                    options.UseSqlServer(connectionString)
                        .EnableSensitiveDataLogging()
                        , ServiceLifetime.Transient);

                var ctsConnectionString = builder.Configuration.GetConnectionString("Cts") ?? throw new InvalidOperationException("Connection string 'Cts' not found.");
                builder.Services.AddDbContextFactory<AOMICTSContext>(options =>
                    options.UseSqlServer(ctsConnectionString)
                        .EnableSensitiveDataLogging()
                        , ServiceLifetime.Transient);

                var linkConnectionString = builder.Configuration.GetConnectionString("Link") ?? throw new InvalidOperationException("Connection string 'Link' not found.");
                builder.Services.AddDbContextFactory<AOMILINKContext>(options =>
                    options.UseSqlServer(linkConnectionString)
                        .EnableSensitiveDataLogging()
                        , ServiceLifetime.Transient);

                var usersDbConnectionString = builder.Configuration.GetConnectionString("Users") ?? throw new InvalidOperationException("Connection string 'Users' not found.");
                builder.Services.AddDbContext<UsersDbContext>(options =>
                    options.UseSqlServer(usersDbConnectionString));

                builder.Services.AddDatabaseDeveloperPageExceptionFilter();
                builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                    .AddEntityFrameworkStores<UsersDbContext>()
                    .AddErrorDescriber<IdentityErrorDescriberForJP>();
                builder.Services.AddRazorPages();
                builder.Services.AddServerSideBlazor()
                    .AddHubOptions(options =>
                    {
                        // Allow Folder Size up to 50MB per request
                        options.MaximumReceiveMessageSize = 50 * 1024 * 1024;
                    });

                builder.Services.AddAuthorization(options =>
                {
                    options.FallbackPolicy = new AuthorizationPolicyBuilder()
                        .RequireAuthenticatedUser()
                        .Build();
                });
                builder.Services.AddScoped<AuthenticationStateProvider, RevalidatingIdentityAuthenticationStateProvider<IdentityUser>>();
                builder.Services.AddFrameworkServices();
                builder.Services.AddMudServices();
                builder.Services.AddApplicationServices();

                var app = builder.Build();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseMigrationsEndPoint();
                }
                else
                {
                    app.UseExceptionHandler("/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();

                app.UseStaticFiles();

                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                app.MapControllers();
                app.MapBlazorHub();
                app.MapFallbackToPage("/_Host");

                app.Run();

            }
            catch (Exception ex)
            {
                logger.Error(ex, "Stopped program because of exception");
                throw;
            }
            finally
            {
                LogManager.Shutdown();
            }
        }
    }
}