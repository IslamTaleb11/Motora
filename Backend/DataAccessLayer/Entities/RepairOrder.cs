using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RepairOrder
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public int VehicleInspectionId { get; set; }

    public decimal TotalPrice { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<RepairOrderPart> RepairOrderParts { get; set; } = new List<RepairOrderPart>();

    public virtual ICollection<RepairOrderService> RepairOrderServices { get; set; } = new List<RepairOrderService>();

    public virtual ICollection<RepairOrderAmendment> RepairOrderAmendments { get; set; } = new List<RepairOrderAmendment>();

    public virtual ICollection<OrdersPreInvoicePayment> OrdersPreInvoicePayments { get; set; } = new List<OrdersPreInvoicePayment>();

    public virtual RepairOrdersInvoice? RepairOrdersInvoice { get; set; }

    public virtual VehicleInspection VehicleInspection { get; set; } = null!;

    public virtual VehiclesRepair? VehiclesRepair { get; set; }

    public virtual ICollection<RepairOrderEmployeeEarning> RepairOrderEmployeeEarnings { get; set; } = new List<RepairOrderEmployeeEarning>();
}
