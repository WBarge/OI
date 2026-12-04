
using Hangfire;
using OI.Data.DBSchemaHelper;
using OI.Integration.Middleware;
using OI.Integration.Security;
using OI.Reporting.Utilities;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

namespace OI.Reporting
{
    /// <summary>
    /// Class Program holds the entry point for the application and is responsible for configuring and running the web host.
    /// </summary>
    public static class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
                
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.ConfigureDi(builder.Configuration);
            builder.Services.HandleDbSchema();
            builder.Services.AddOiJwtBearer(builder.Configuration);
            builder.Services.AddOiAuthorization();

            // The company logo is the one anonymous endpoint (the OI.Auth login page shows it): throttle it per IP.
            builder.Services.AddRateLimiter(o =>
            {
                o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                o.AddPolicy("logo", ctx => RateLimitPartition.GetFixedWindowLimiter(
                    ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) }));
            });

            builder.Services.AddHangfire(config =>
            {
                string hangFireConnectionString = builder.Configuration["HangFireConnectionstring"] ?? throw new InvalidOperationException("Connection to hangfire not found.");

                config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseSqlServerStorage(hangFireConnectionString);
            });
            
            builder.Services.AddHangfireServer();


            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi().AllowAnonymous(); 
                //app.MapScalarApiReference();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
                app.UseHangfireDashboard(@"/jobs");
                //app.Lifetime.ApplicationStarted.Register(() =>
                //{
                //    //The project is configured to launch the Swagger UI in a browser when the application starts
                //    //This code will cause another browser window to open using the Scalar.AspNetCore package to launch when the application starts.
                //    //The code checks for the presence of Google Chrome Canary and uses it if available; otherwise, it falls back to the default browser.
                //    //Google Chrome Canary is the preferred browser to use while building Web API applications
                //    string canary = Path.Combine(
                //        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                //        @"Google\Chrome SxS\Application\chrome.exe");

                //    const string URL = @"https://localhost:7128/scalar";

                //    Process.Start(new ProcessStartInfo
                //    {
                //        FileName = File.Exists(canary) ? canary : URL, // fall back to default browser
                //        Arguments = File.Exists(canary) ? $"{URL}" : "",
                //        UseShellExecute = true
                //    });
                //});
            }

            app.UseUiExceptionHandler();

            app.UseCors(policyBuilder =>
            {
                policyBuilder.AllowAnyOrigin();
                policyBuilder.AllowAnyMethod();
                policyBuilder.AllowAnyHeader();
            });


            app.UseHttpsRedirection();

            app.UseHangfireDashboard(@"/jobs");

            app.UseRateLimiter();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseClientContext();   // who is calling: needs the user from the two lines above


            app.MapControllers();

            app.Run();
        }
    }
}
