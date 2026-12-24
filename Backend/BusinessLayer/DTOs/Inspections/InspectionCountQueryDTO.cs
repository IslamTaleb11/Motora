namespace BusinessLayer.DTOs.Inspections;

/// <summary>
/// Query parameters for the vehicle inspection count endpoint.
/// No pagination: the endpoint always counts all matching records.
/// </summary>
public class InspectionCountQueryDTO : InspectionFilterDTO
{
}
