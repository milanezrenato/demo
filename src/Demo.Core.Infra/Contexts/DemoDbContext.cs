using Microsoft.EntityFrameworkCore;
using RDM.Core.Application.Interfaces;
using RDM.Core.Infra.Data.Contexts;
using RDM.Core.Infra.Data.Interceptors;

namespace Demo.Core.Infra.Contexts;

public class DemoDbContext(
    DbContextOptions<DemoDbContext> options,
    ITenantContext tenantContext,
    AuditingInterceptor auditingInterceptor)
    : BaseDbContext(options, tenantContext, auditingInterceptor)
{
    // 2. O construtor repassa as dependências para a classe pai (base)

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Chama o base para aplicar as configurações globais (Audit Filter, etc)
        base.OnModelCreating(modelBuilder);

        // 2. Aplica as configurações específicas deste Assembly (City e Customer)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DemoDbContext).Assembly);
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 1. Chama a configuração base (Tenta pegar a conexão do Tenant Real)
        base.OnConfiguring(optionsBuilder);

        // 2. Se a base não conseguiu configurar (porque estamos rodando Migration/Design-Time)
        // Nós forçamos uma configuração "Dummy" apenas para o EF Core saber que é Postgres.
        if (!optionsBuilder.IsConfigured)
        {
            // Essa string não precisa ser válida para conectar, 
            // só precisa existir para o EF saber o Dialeto (Postgres)
            optionsBuilder.UseNpgsql("Host=localhost;Database=rdm_design_time;Username=postgres;Password=postgres");
        }
    }
}