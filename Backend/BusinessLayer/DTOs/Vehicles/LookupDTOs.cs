namespace BusinessLayer.DTOs.Vehicles;

public class CompanyDTO
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
}

public class ModelDTO
{
    public int Id { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int TypeId { get; set; }
    public string typeName { get; set; } = string.Empty;
}

public class FuelTypeDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
