using Demo.Core.Application.Services.Cities;
using Demo.Core.Application.Services.Cities.Interfaces;
using Demo.Core.Application.Services.Customers;
using Demo.Core.Application.Services.Customers.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Core.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddDemoApplication(this IServiceCollection services)
    {
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<ICustomerService, CustomerService>();
        
        return services;
    }
}