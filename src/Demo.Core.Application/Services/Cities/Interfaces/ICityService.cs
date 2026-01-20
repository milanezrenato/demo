
using Demo.Core.Application.Services.Cities.Dtos;
using RDM.Core.Domain.Primitives;

namespace Demo.Core.Application.Services.Cities.Interfaces;

public interface ICityService
{
    Task<Result<List<CityResponse>>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<CityResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}