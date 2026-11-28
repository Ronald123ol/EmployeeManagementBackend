using FluentValidation;

namespace EmployeeManagement.Application.Features.Departments.Commands.UpdateDepartment;

public sealed class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El identificador del departamento es obligatorio.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del departamento es obligatorio.")
            .Length(2, 15).WithMessage("El código debe tener entre 2 y 15 caracteres.")
            .Matches("^[A-Za-z0-9_-]+$").WithMessage("El código solo puede contener letras, números, guiones y guiones bajos.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del departamento es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del departamento no puede exceder 100 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(300).WithMessage("La descripción no puede exceder 300 caracteres.");
    }
}
