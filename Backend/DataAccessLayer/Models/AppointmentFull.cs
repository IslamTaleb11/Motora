using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public class AppointmentFull
{
    public int Id { get; set; }
    public DateTime DateTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public byte Status { get; set; }

    public CustomerInfo? Customer { get; set; }
    public VehicleInfo? Vehicle { get; set; }
    public List<ComplaintInfo> Complaints { get; set; } = new List<ComplaintInfo>();
}

public class CustomerInfo
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
}

public class VehicleInfo
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = null!;
    public short Year { get; set; }
    public string? Make { get; set; }
    public string? Model { get; set; }
}

public class ComplaintInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}
