using EmployeeManagement.Domain.Common;

namespace EmployeeManagement.Domain.ValueObjects;

/// <summary>
/// Value Object que representa y valida una Cédula de Identidad y Electoral de la República Dominicana (11 dígitos, módulo 10).
/// </summary>
public sealed record DominicanId
{
    private static readonly int[] Weights = [1, 2, 1, 2, 1, 2, 1, 2, 1, 2];

    private DominicanId(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public string Formatted => $"{Value[..3]}-{Value.Substring(3, 7)}-{Value[10]}";

    public static Result<DominicanId> Create(string? rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
        {
            return Error.Validation("DominicanId.Empty", "La cédula dominicana es obligatoria.");
        }

        string normalized = Normalize(rawInput);

        if (normalized.Length != 11 || !normalized.All(char.IsAsciiDigit))
        {
            return Error.Validation(
                "DominicanId.InvalidFormat",
                "La cédula dominicana debe contener exactamente 11 dígitos numéricos (ej. 001-1234567-3).");
        }

        if (normalized.StartsWith("000", StringComparison.Ordinal))
        {
            return Error.Validation(
                "DominicanId.InvalidMunicipality",
                "El código de municipio de la cédula dominicana (primeros 3 dígitos) no puede ser '000'.");
        }

        if (!HasValidCheckDigit(normalized))
        {
            return Error.Validation(
                "DominicanId.InvalidCheckDigit",
                "La cédula dominicana ingresada no es válida. Verifica el último dígito.");
        }

        return new DominicanId(normalized);
    }

    public static DominicanId FromDatabase(string storedValue) => new(Normalize(storedValue));

    public static bool IsValid(string? rawInput) => Create(rawInput).IsSuccess;

    public static string Normalize(string rawInput) =>
        rawInput.Trim().Replace("-", string.Empty, StringComparison.Ordinal).Replace(" ", string.Empty, StringComparison.Ordinal);

    private static bool HasValidCheckDigit(string digits)
    {
        int sum = 0;

        for (int i = 0; i < 10; i++)
        {
            int digit = digits[i] - '0';
            int product = digit * Weights[i];

            if (product >= 10)
            {
                product = (product / 10) + (product % 10);
            }

            sum += product;
        }

        int expectedCheckDigit = (10 - (sum % 10)) % 10;
        int actualCheckDigit = digits[10] - '0';

        return expectedCheckDigit == actualCheckDigit;
    }

    public override string ToString() => Formatted;
}
