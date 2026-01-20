using RDM.Core.Application.Interfaces;

namespace Demo.Core.Infra.Tenancy;

public class DemoTenantStore : ITenantStore
{
    private readonly List<TenantConfiguration> _tenants = new();

    public DemoTenantStore()
    {
        // --- TENANT 1: COCA-COLA (Server 01) ---
        _tenants.Add(new TenantConfiguration(
            Id: Guid.Parse("11111111-1111-1111-1111-111111111111"), // ID para usar no Header
            Identifier: "cocacola",
            Schema: "cocacola",
            // Conecta no Server 01
            ConnectionString: "Host=db-dev-01.ckzgmgw62xh6.us-east-1.rds.amazonaws.com;Database=postgres;Username=postgres;Password=NHWP5dSQEgKkn6"
        ));
        _tenants.Add(new TenantConfiguration(
            Id: Guid.Parse("11111111-1111-1111-1111-111111111112"), // ID para usar no Header
            Identifier: "renato",
            Schema: "renato",
            // Conecta no Server 01
            ConnectionString: "Host=db-dev-01.ckzgmgw62xh6.us-east-1.rds.amazonaws.com;Database=postgres;Username=postgres;Password=NHWP5dSQEgKkn6"
        ));

        // --- TENANT 2: ADIDAS (Server 02) ---
        _tenants.Add(new TenantConfiguration(
            Id: Guid.Parse("22222222-2222-2222-2222-222222222222"), // ID para usar no Header
            Identifier: "adidas",
            Schema: "adidas",
            // Conecta no Server 02
            ConnectionString: "Host=db-dev-02.ckzgmgw62xh6.us-east-1.rds.amazonaws.com;Database=postgres;Username=postgres;Password=NHWP5dSQEgKkn6"
        ));
    }

    public Task<TenantConfiguration?> GetTenantAsync(Guid tenantId)
    {
        var tenant = _tenants.FirstOrDefault(t => t.Id == tenantId);
        return Task.FromResult(tenant);
    }

    public Task<TenantConfiguration?> GetTenantByIdentifierAsync(string identifier)
    {
        var tenant = _tenants.FirstOrDefault(t => t.Identifier.Equals(identifier, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(tenant);
    }
}