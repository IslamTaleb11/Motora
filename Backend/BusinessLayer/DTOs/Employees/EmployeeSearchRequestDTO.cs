namespace BusinessLayer.DTOs.Employees;

public class EmployeeSearchRequestDTO
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SearchTerm { get; set; } = string.Empty;
    public bool IncludeInactive { get; set; } = false;
}
