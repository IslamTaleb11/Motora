using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleDamageImage
{
    public int Id { get; set; }

    public int VehicleCheckInId { get; set; }

    public string ImagePath { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual VehicleCheckIn VehicleCheckIn { get; set; } = null!;
}
