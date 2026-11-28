namespace EmployeeManagement.Domain.Enums;

public enum ContractType
{
    Indefinite = 1,
    FixedTerm = 2,
    Temporary = 3,
    Internship = 4
}

public static class ContractTypeExtensions
{
    public static string GetDisplayName(this ContractType contractType) => contractType switch
    {
        ContractType.Indefinite => "Por Tiempo Indefinido",
        ContractType.FixedTerm => "Por Tiempo Determinado",
        ContractType.Temporary => "Por Obra o Servicio Determinado",
        ContractType.Internship => "Pasantía",
        _ => contractType.ToString()
    };
}
