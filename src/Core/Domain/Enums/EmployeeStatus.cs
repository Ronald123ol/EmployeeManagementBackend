namespace EmployeeManagement.Domain.Enums;

public enum EmployeeStatus
{
    Active = 1,
    Vacation = 2,
    OnLeave = 3,
    Terminated = 4
}

public static class EmployeeStatusExtensions
{
    public static string GetDisplayName(this EmployeeStatus status) => status switch
    {
        EmployeeStatus.Active => "Activo",
        EmployeeStatus.Vacation => "En Vacaciones",
        EmployeeStatus.OnLeave => "En Licencia",
        EmployeeStatus.Terminated => "Desvinculado",
        _ => status.ToString()
    };
}
