using Demo.Core.Application.Services.Customers.Dtos;
using Demo.Core.Application.Services.Customers.Interfaces;
using Demo.Core.Domain.Entities.Cities;
using Demo.Core.Domain.Entities.Customers;
using RDM.Core.Domain.Primitives;
using RDM.Core.Domain.Repositories;

namespace Demo.Core.Application.Services.Customers;

public class CustomerService(
    IRepository<Customer> customerRepository, // Repositório de Escrita/Leitura
    IReadRepository<City> cityRepository,     // Repositório de Leitura (para validar FK)
    IUnitOfWork unitOfWork) 
    : ICustomerService
{
    public async Task<Result<Guid>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        // 1. Valida se a cidade existe (Regra de Negócio)
        // Isso vai buscar no schema public automaticamente
        var cityExists = await cityRepository.ExistsAsync(c => c.Id == request.CityId, cancellationToken);
        if (!cityExists)
        {
            return Result<Guid>.Failure(Error.Validation("Customer.CityNotFound", "The selected city does not exist."));
        }

        // 2. Valida duplicidade de documento (no schema do tenant)
        var docExists = await customerRepository.ExistsAsync(c => c.Document == request.Document, cancellationToken);
        if (docExists)
        {
            return Result<Guid>.Failure(Error.Validation("Customer.Duplicate", "Customer document already exists."));
        }

        // 3. Cria
        var customer = new Customer(request.Name, request.Email, request.Document, request.CityId);
        
        customerRepository.Add(customer);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<Guid>.Success(customer.Id);
    }

    public async Task<Result> UpdateAsync(UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(request.Id, cancellationToken);
        if (customer is null)
            return Result.Failure(Error.NotFound("Customer.NotFound", "Customer not found."));

        // Valida cidade se mudou
        if (customer.CityId != request.CityId)
        {
             var cityExists = await cityRepository.ExistsAsync(c => c.Id == request.CityId, cancellationToken);
             if (!cityExists)
                return Result.Failure(Error.Validation("Customer.CityNotFound", "The selected city does not exist."));
        }

        customer.Update(request.Name, request.Email, request.CityId);
        
        customerRepository.Update(customer);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        if (customer is null)
            return Result.Failure(Error.NotFound("Customer.NotFound", "Customer not found."));

        customerRepository.Remove(customer); // Soft Delete automático
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<CustomerResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        // Aqui temos um ponto de atenção: O repositório genérico padrão não faz Include.
        // Para trazer o nome da cidade, ou fazemos duas queries ou implementamos um Specification/Query Customizada.
        // Pelo "Baby Steps", faremos duas queries (rápido e funcional), mas em produção usaríamos Specification.
        
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        if (customer is null)
            return Result<CustomerResponse>.Failure(Error.NotFound("Customer.NotFound", "Customer not found."));

        var city = await cityRepository.GetByIdAsync(customer.CityId, cancellationToken);
        var cityName = city?.Name ?? "Unknown";
        var cityState = city?.State ?? "--";

        return Result<CustomerResponse>.Success(new CustomerResponse(
            customer.Id, customer.Name, customer.Email, customer.Document, cityName, cityState));
    }

    public async Task<Result<List<CustomerResponse>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var customers = await customerRepository.GetAllAsync(cancellationToken);
        
        // CUIDADO: N+1 problem aqui no Baby Steps. 
        // Em produção usaríamos .Include(c => c.City) no repositório.
        // Como é demo, aceitaremos isso ou carregamos as cidades em memória.
        
        // Otimização simples: Carregar cidades em cache/memoria
        var cityIds = customers.Select(c => c.CityId).Distinct().ToList();
        // Repository genérico Find
        var cities = await cityRepository.FindAsync(c => cityIds.Contains(c.Id), cancellationToken); 
        var cityDict = cities.ToDictionary(c => c.Id, c => c);

        var response = customers.Select(c =>
        {
            var city = cityDict.TryGetValue(c.CityId, out var ct) ? ct : null;
            return new CustomerResponse(c.Id, c.Name, c.Email, c.Document, city?.Name ?? "", city?.State ?? "");
        }).ToList();

        return Result<List<CustomerResponse>>.Success(response);
    }
}