using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Enums;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Commands.ChangeEmployeeStatus;

public sealed record ChangeEmployeeStatusCommand(
    Guid Id,
    EmployeeStatus Status) : IRequest<Result<EmployeeDto>>;
