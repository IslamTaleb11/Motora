using Shared.Enums;

namespace BusinessLayer.DTOs.Inspections;

public class VehicleInspectionDetailsDTO
{
    public int VehicleInspectionId { get; set; }
    public int VehicleCheckInId { get; set; }
    public int MechanicId { get; set; }
    public string? MechanicName { get; set; }
    public string? GeneralDiagnosis { get; set; }
    public string? Notes { get; set; }
    public DateTime InspectedAt { get; set; }
    public InspectionStatusEnum.enStatus Status { get; set; }
    public VehicleInspectionVehicleDTO? Vehicle { get; set; }
    public VehicleInspectionCustomerDTO? Customer { get; set; }
    public VehicleInspectionCheckInDTO? VehicleCheckIn { get; set; }
    public List<VehicleInspectionItemDTO> InspectionItems { get; set; } = new List<VehicleInspectionItemDTO>();
    public List<VehicleInspectionPartDTO> Parts { get; set; } = new List<VehicleInspectionPartDTO>();
    public List<VehicleInspectionServiceDTO> Services { get; set; } = new List<VehicleInspectionServiceDTO>();
}

public class VehicleInspectionVehicleDTO
{
    public int Id { get; set; }
    public string? PlateNumber { get; set; }
    public string? Make { get; set; }
    public string? Model { get; set; }
}

public class VehicleInspectionCustomerDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
}

public class VehicleInspectionCheckInDTO
{
    public DateTime CheckedInAt { get; set; }
    public byte FuelLevel { get; set; }
    public string? Notes { get; set; }
}

public class VehicleInspectionItemDTO
{
    public int InspectionItemId { get; set; }
    public string? Name { get; set; }
    public InspectionItemStatus.enInspectionItemStatus Status { get; set; }
    public string? Notes { get; set; }
}

public class VehicleInspectionPartDTO
{
    public int PartId { get; set; }
    public string? Name { get; set; }
    public int Quantity { get; set; }
}

public class VehicleInspectionServiceDTO
{
    public int ServiceId { get; set; }
    public string? Name { get; set; }
}
