using FluentValidation;

namespace EmployeeManagement.Application.Features.Employees.Commands.ChangeEmployeeStatus;

public sealed class ChangeEmployeeStatusCommandValidator : AbstractValidator<ChangeEmployeeStatusCommand>
{
    public ChangeEmployeeStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El identificador del empleado es obligatorio.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("El estado laboral especificado no es válido.");
    }
}
