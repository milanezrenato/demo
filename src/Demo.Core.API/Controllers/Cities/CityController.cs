using Demo.Core.Application.Services.Cities.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Core.API.Controllers.Cities;

[ApiController]
[Route("api/cities")]
public class CityController(ICityService cityService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await cityService.GetAllAsync(cancellationToken);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await cityService.GetByIdAsync(id, cancellationToken);

        if (result.IsFailure)
            return NotFound(result.Error); // Simplificação: Retornando 404 se não achar

        return Ok(result.Value);
    }
}