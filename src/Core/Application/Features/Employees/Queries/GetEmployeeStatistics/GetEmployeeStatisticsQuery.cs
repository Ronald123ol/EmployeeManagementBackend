using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Domain.Common;
using MediatR;

namespace EmployeeManagement.Application.Features.Employees.Queries.GetEmployeeStatistics;

public sealed record GetEmployeeStatisticsQuery : IRequest<Result<EmployeeStatisticsDto>>;
