using Demo.Core.Infra.Contexts;
using Demo.Core.Infra.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using RDM.Core.Application.Interfaces;
using RDM.Core.Infra.Data; 

namespace Demo.Core.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddDemoInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ITenantStore, DemoTenantStore>();
        services.AddInfrastructureData<DemoDbContext>();

        return services;
    }
}