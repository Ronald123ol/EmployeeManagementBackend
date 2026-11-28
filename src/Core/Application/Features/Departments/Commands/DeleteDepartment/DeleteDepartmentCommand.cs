using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Departments.Commands.DeleteDepartment;

public sealed record DeleteDepartmentCommand(Guid Id) : IRequest<Result>;
