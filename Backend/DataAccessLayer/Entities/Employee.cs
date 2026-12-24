using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Employee
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RoleId { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ICollection<PayrollDetail> PayrollDetails { get; set; } = new List<PayrollDetail>();

    public virtual ICollection<EmployeePayment> CreatedEmployeePayments { get; set; } = new List<EmployeePayment>();

    public virtual ICollection<EmployeeCompensation> EmployeeCompensations { get; set; } = new List<EmployeeCompensation>();

    public virtual ICollection<VehicleInspection> VehicleInspections { get; set; } = new List<VehicleInspection>();

    public virtual User User { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<RepairOrderServiceEmployee> RepairOrderServiceEmployees { get; set; } = new List<RepairOrderServiceEmployee>();

    public virtual ICollection<RepairOrderAmendmentServiceEmployee> RepairOrderAmendmentServiceEmployees { get; set; } = new List<RepairOrderAmendmentServiceEmployee>();

    public virtual ICollection<RepairOrderAmendmentServiceEmployeeAdditionalHour> CreatedAmendmentAdditionalHours { get; set; } = new List<RepairOrderAmendmentServiceEmployeeAdditionalHour>();

    public virtual ICollection<RepairOrderAmendmentServiceEmployeeAdditionalHour> ReviewedAmendmentAdditionalHours { get; set; } = new List<RepairOrderAmendmentServiceEmployeeAdditionalHour>();

    public virtual ICollection<RepairOrderAmendmentServiceEmployeeWorkSession> StartedAmendmentWorkSessions { get; set; } = new List<RepairOrderAmendmentServiceEmployeeWorkSession>();

    public virtual ICollection<RepairOrderAmendmentServiceEmployeeWorkSession> EndedAmendmentWorkSessions { get; set; } = new List<RepairOrderAmendmentServiceEmployeeWorkSession>();

    public virtual ICollection<RepairOrderEmployeeEarning> RepairOrderEmployeeEarnings { get; set; } = new List<RepairOrderEmployeeEarning>();
}
