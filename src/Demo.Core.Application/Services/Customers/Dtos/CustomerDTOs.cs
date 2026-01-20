namespace Demo.Core.Application.Services.Customers.Dtos;

public record CreateCustomerRequest(string Name, string Email, string Document, Guid CityId);
public record UpdateCustomerRequest(Guid Id, string Name, string Email, Guid CityId);
public record CustomerResponse(Guid Id, string Name, string Email, string Document, string CityName, string CityState);