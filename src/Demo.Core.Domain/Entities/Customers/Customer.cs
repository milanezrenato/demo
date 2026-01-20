using Demo.Core.Domain.Entities.Cities;
using RDM.Core.Domain.Abstractions;

namespace Demo.Core.Domain.Entities.Customers;

public class Customer : AuditableEntity
{
    private Customer() { }

    public Customer(string name, string email, string document, Guid cityId)
    {
        Name = name;
        Email = email;
        Document = document;
        CityId = cityId;
    }

    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    
    // Relacionamento
    public Guid CityId { get; private set; }
    public City? City { get; private set; } // Propriedade de navegação

    public void Update(string name, string email, Guid cityId)
    {
        Name = name;
        Email = email;
        CityId = cityId;
    }
}