using Demo.Core.Application.Services.Customers.Dtos;
using RDM.Core.Domain.Primitives;

namespace Demo.Core.Application.Services.Customers.Interfaces;

public interface ICustomerService
{
    Task<Result<Guid>> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    Task<Result> UpdateAsync(UpdateCustomerRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<Result<CustomerResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Result<List<CustomerResponse>>> GetAllAsync(CancellationToken cancellationToken);
}