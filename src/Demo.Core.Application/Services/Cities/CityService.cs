using Demo.Core.Application.Services.Cities.Dtos;
using Demo.Core.Application.Services.Cities.Interfaces;
using Demo.Core.Domain.Entities.Cities;
using RDM.Core.Domain.Primitives;
using RDM.Core.Domain.Repositories;

namespace Demo.Core.Application.Services.Cities;

public class CityService(IReadRepository<City> repository) : ICityService
{
    public async Task<Result<List<CityResponse>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var cities = await repository.GetAllAsync(cancellationToken);
        
        var response = cities
            .Select(c => new CityResponse(c.Id, c.Name, c.State, c.IbgeCode))
            .ToList();

        return Result<List<CityResponse>>.Success(response);
    }

    public async Task<Result<CityResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var city = await repository.GetByIdAsync(id, cancellationToken);
        
        if (city is null)
            return Result<CityResponse>.Failure(Error.NotFound("City.NotFound", "City not found"));

        return Result<CityResponse>.Success(new CityResponse(city.Id, city.Name, city.State, city.IbgeCode));
    }
}