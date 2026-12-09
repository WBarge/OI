using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OI.Business.Managers.Auth;
using OI.Business.Managers.Order;
using OI.Business.Managers.Reporting;
using OI.Business.Service;
using OI.Glue.Managers.Auth;
using OI.Glue.Managers.Order;
using OI.Glue.Managers.Reporting;
using OI.Glue.Models.Auth;
using OI.Glue.Services;

namespace OI.Business;

/// <summary>
/// Class BusinessDi is responsible for configuring dependency injection for the OI.Business project.
/// </summary>
public static class BusinessDi
{
    /// <summary>
    /// Configures dependency injection for the OI.Business project
    /// by registering services and dependencies with the provided IServiceCollection.
    /// This specific configuration is for the OI.Service API application
    /// </summary>
    /// <param name="services">The services.</param>
    public static void ConfigureServiceDi(IServiceCollection services)
    {
        AddCommonDependencies(services);
    }

    /// <summary>
    /// Configures dependency injection for the OI.Business project
    /// by registering services and dependencies with the provided IServiceCollection.
    /// This specific configuration is for the OI.Reporting API application
    /// </summary>
    /// <param name="services">The services.</param>
    public static void ConfigureReportingDi(IServiceCollection services)
    {
        AddCommonDependencies(services);
        services.AddScoped<ICompanyProfileService, CompanyProfileService>();
        services.AddScoped<IReportFactory, ReportFactory>();
        services.AddScoped<IReportOrchestrator, ReportOrchestrator>();
        services.AddScoped<IOrderReportManager, OrderReportManager>();
        services.AddScoped<ICustomerReportManager, CustomerReportManager>();
        services.AddScoped<IProductReportManager, ProductReportManager>();
        services.AddScoped<IReportResultManager, ReportResultManager>();
        services.AddScoped<IUserReportManager, UserReportManager>();

    }

    /// <summary>
    /// Configures dependency injection for the OI.Business project
    /// by registering services and dependencies with the provided IServiceCollection.
    /// This specific configuration is for the OI.Auth API application.
    /// Deliberately does not register the order managers.
    /// The application must also provide IPasswordService, IUserSessionRevoker and TimeProvider.
    /// Register your own AuthPolicy first to change the lockout or password rules.
    /// </summary>
    /// <param name="services">The services.</param>
    public static void ConfigureAuthDi(IServiceCollection services)
    {
        services.TryAddSingleton(new AuthPolicy());
        services.AddScoped<IAuthManager, AuthManager>();
        services.AddScoped<IAuthAdminManager, AuthAdminManager>();
    }

    /// <summary>
    /// Configure dependencies that are common to all services
    /// </summary>
    /// <param name="services"></param>
    private static void AddCommonDependencies(IServiceCollection services)
    {
        services.AddScoped<IStateManager, StateManager>();
        services.AddScoped<IOrderManager, OrderManager>();
        services.AddScoped<ICustomerManager, CustomerManager>();
    }

}
