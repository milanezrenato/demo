using Demo.Core.API.Filters;
using Demo.Core.Infra;
using Demo.Core.Application;
using Microsoft.OpenApi;
using RDM.Core.Infra.CrossCutting;
using RDM.Core.Infra.CrossCutting.Middlewares;


var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

// --- 1. Configuração de Services ---

// Adiciona suporte a Controllers (pois criamos CityController e CustomerController)
services.AddControllers();

// Configuração do Swagger/OpenAPI para documentar e testar
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Demo Multi-Tenant API", 
        Version = "v1" 
    });

    // Registra o nosso filtro que injeta o Header
    c.OperationFilter<TenantHeaderOperationFilter>();
});

// Nossas Camadas (Kernel e Demo)
services.AddCrossCutting();          // Registra serviços básicos do Kernel
services.AddDemoInfrastructure();    // Registra Contexto, TenantStore e Repositórios
services.AddDemoApplication();       // Registra Services (CustomerService, etc)

var app = builder.Build();

// --- 2. Configuração do Pipeline (Middleware) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Habilita a interface visual http://localhost:xxxx/swagger
}

app.UseHttpsRedirection();

app.UseAuthorization();

// === O PULO DO GATO ===
// Precisamos ativar o Middleware que lê o Header "X-Tenant-Id".
// Se não colocar isso, o TenantContext ficará sempre vazio/null.
app.UseMiddleware<TenantMiddleware>(); 

// Mapeia os Controllers que criamos
app.MapControllers();

app.Run();