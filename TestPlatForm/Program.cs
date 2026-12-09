using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OI.Business;
using OI.Business.Reports;
using OI.Business.Reports.User.SalesByUserReport;
using OI.Business.Reports.User.UserOrderBreakDownReport;
using OI.Business.Service;
using OI.Data;
using OI.Glue.Security;
using OI.Glue.Services;
using OI.Integration;
using OI.Integration.Security;

namespace TestPlatForm
{
    internal static class Program
    {
        static async Task Main()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddUserSecrets(typeof(Program).Assembly, optional: true)
                .Build();

            Console.WriteLine("Configuration loaded successfully.");
            Console.WriteLine($"ApplicationName: {configuration["AppSettings:ApplicationName"]}");
            
            //yes do the service location pattern here, but only for testing purposes
            ServiceCollection services = new ServiceCollection();
            
            services.AddOiJwtBearer(configuration);
            services.AddOiAuthorization();


            services.AddLogging(builder =>
            {
                builder.AddConfiguration(configuration.GetSection("Logging")); // imported indirectly from oi.reporting project
                builder.AddConsole();   // imported indirectly from oi.reporting project
                builder.SetMinimumLevel(LogLevel.Debug);
            });
            ConfigureDi(services,configuration);

            using ServiceProvider provider = services.BuildServiceProvider();
            using IServiceScope scope = provider.CreateScope();
            IReportFactory factory = scope.ServiceProvider.GetRequiredService<IReportFactory>();
            await GenerateReport(factory);
        }

        public static async Task GenerateReport(IReportFactory factory)
        {
            const string FILE_RESULT = @"d:\temp\DEVELOPMENT_REPORT.pdf";

            Guid reportId = Guid.NewGuid();

            BaseReport report = factory.GetReport<UserOrderBreakDown>(reportId, []);
            byte[] reportResult = await report.GenerateReportAsync(CancellationToken.None);

            // ReSharper disable once MethodHasAsyncOverload
            File.WriteAllBytes(FILE_RESULT,reportResult);

        }

        public static void ConfigureDi(IServiceCollection services, IConfiguration configuration)
        {
            DataDi.ConfigureReportingDi(services, configuration);
            BusinessDi.ConfigureReportingDi(services);

            services.AddProductManagerClient(configuration);
            // The company details (name, address, logo...) the UI uploads when it starts; report generation reads them from here.
            services.AddSingleton<IClientContext>(new FakeUserContext());
            services.AddScoped<ICompanyProfileService, CompanyProfileService>();
            services.AddProductManagerClient(configuration);
        }   

    }

}
