namespace EmployeeManagement.Application.Exceptions;

public sealed class ValidationAppException : Exception
{
    public ValidationAppException(IReadOnlyDictionary<string, string[]> errors)
        : base("Se produjeron uno o más errores de validación.")
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
