using RDM.Core.Domain.Abstractions;

namespace Demo.Core.Domain.Entities.Cities;

public class City : AuditableEntity
{
    private City() { }

    public City(string name, string state, int ibgeCode)
    {
        Name = name;
        State = state;
        IbgeCode = ibgeCode;
    }

    public string Name { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty; // UF: SP, RJ, etc.
    public int IbgeCode { get; private set; } // Código único do IBGE
}