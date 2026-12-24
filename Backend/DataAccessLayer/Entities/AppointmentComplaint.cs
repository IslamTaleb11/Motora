using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class AppointmentComplaint
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }

    public int ComplainId { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual CustomerComplaint Complain { get; set; } = null!;
}
