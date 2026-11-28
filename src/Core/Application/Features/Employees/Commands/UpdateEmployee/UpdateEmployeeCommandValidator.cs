using FluentValidation;

namespace EmployeeManagement.Application.Features.Employees.Commands.UpdateEmployee;

public sealed class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El identificador del empleado es obligatorio.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("El nombre del empleado es obligatorio.")
            .MaximumLength(80).WithMessage("El nombre no puede exceder 80 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido del empleado es obligatorio.")
            .MaximumLength(80).WithMessage("El apellido no puede exceder 80 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico no es válido.")
            .MaximumLength(150).WithMessage("El correo electrónico no puede exceder 150 caracteres.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("El número telefónico es obligatorio.")
            .Matches(@"^(\+?1[-\s]?)?(809|829|849)[-\s]?\d{3}[-\s]?\d{4}$")
            .WithMessage("El teléfono debe tener un código de área válido de República Dominicana (809, 829 o 849), ej. 809-555-1234.");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("El cargo o puesto es obligatorio.")
            .MaximumLength(100).WithMessage("El cargo no puede exceder 100 caracteres.");

        RuleFor(x => x.DepartmentId)
            .NotEmpty().WithMessage("El departamento es obligatorio.");

        RuleFor(x => x.MonthlyGrossSalary)
            .GreaterThan(0).WithMessage("El salario bruto mensual debe ser mayor que RD$ 0.00.")
            .LessThanOrEqualTo(10_000_000m).WithMessage("El salario bruto mensual excede el límite permitido.");

        RuleFor(x => x.ContractType)
            .IsInEnum().WithMessage("El tipo de contrato especificado no es válido.");

        RuleFor(x => x.Province)
            .IsInEnum().WithMessage("La provincia especificada no es válida.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("El estado laboral especificado no es válido.");
    }
}
