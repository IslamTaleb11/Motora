using System;
using System.Collections.Generic;
using DataAccessLayer.Configuration;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentComplaint> AppointmentComplaints { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerComplaint> CustomerComplaints { get; set; }

    public virtual DbSet<CustomerVehicle> CustomerVehicles { get; set; }

    public virtual DbSet<FuelType> FuelTypes { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeePayment> EmployeePayments { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<PayrollDetail> PayrollDetails { get; set; }

    public virtual DbSet<EmployeeCompensation> EmployeeCompensations { get; set; }

    public virtual DbSet<GeneralSetting> GeneralSettings { get; set; }

    public virtual DbSet<InspectionItem> InspectionItems { get; set; }

    public virtual DbSet<Part> Parts { get; set; }

    public virtual DbSet<PartBrand> PartBrands { get; set; }

    public virtual DbSet<PartCategory> PartCategories { get; set; }

    public virtual DbSet<PartsPurchase> PartsPurchases { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<PurchasesItem> PurchasesItems { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<RepairOrder> RepairOrders { get; set; }

    public virtual DbSet<RepairOrderPart> RepairOrderParts { get; set; }

    public virtual DbSet<RepairOrderService> RepairOrderServices { get; set; }

    public virtual DbSet<RepairOrdersInvoice> RepairOrdersInvoices { get; set; }

    public virtual DbSet<RepairOrdersPayment> RepairOrdersPayments { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierPart> SupplierParts { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<VehicleCheckIn> VehicleCheckIns { get; set; }

    public virtual DbSet<VehicleCheckInCustomerComplaint> VehicleCheckInCustomerComplaints { get; set; }

    public virtual DbSet<VehicleCompany> VehicleCompanies { get; set; }

    public virtual DbSet<VehicleDamageImage> VehicleDamageImages { get; set; }

    public virtual DbSet<VehicleInspection> VehicleInspections { get; set; }

    public virtual DbSet<VehicleInspectionItem> VehicleInspectionItems { get; set; }

    public virtual DbSet<VehicleInspectionsPart> VehicleInspectionsParts { get; set; }

    public virtual DbSet<VehicleInspectionsService> VehicleInspectionsServices { get; set; }

    public virtual DbSet<VehicleModel> VehicleModels { get; set; }
    public virtual DbSet<VehicleType> VehicleTypes { get; set; }
    public virtual DbSet<VehicleFuel> VehicleFuels { get; set; }

    public virtual DbSet<VehiclesRepair> VehiclesRepairs { get; set; }

    public virtual DbSet<StockMovement> StockMovements { get; set; }
    public virtual DbSet<StockReservation> StockReservations { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<PaymentRefund> PaymentRefunds { get; set; }

    public virtual DbSet<OrdersPreInvoicePayment> OrdersPreInvoicePayments { get; set; }

    public virtual DbSet<RepairOrderServiceEmployee> RepairOrderServiceEmployees { get; set; }
    public virtual DbSet<RepairOrderServiceEmployeeWorkSession> RepairOrderServiceEmployeeWorkSessions { get; set; }
    public virtual DbSet<RepairOrderServiceEmployeeAdditionalHour> RepairOrderServiceEmployeeAdditionalHours { get; set; }
    public virtual DbSet<RepairOrderEmployeeEarning> RepairOrderEmployeeEarnings { get; set; }
    public virtual DbSet<RepairOrderEmployeeEarningDetail> RepairOrderEmployeeEarningDetails { get; set; }
    public virtual DbSet<RepairOrderAmendment> RepairOrderAmendments { get; set; }
    public virtual DbSet<RepairOrderAmendmentPart> RepairOrderAmendmentParts { get; set; }
    public virtual DbSet<RepairOrderAmendmentService> RepairOrderAmendmentServices { get; set; }
    public virtual DbSet<RepairOrderAmendmentServiceEmployee> RepairOrderAmendmentServiceEmployees { get; set; }
    public virtual DbSet<RepairOrderAmendmentServiceEmployeeAdditionalHour> RepairOrderAmendmentServiceEmployeeAdditionalHours { get; set; }
    public virtual DbSet<RepairOrderAmendmentServiceEmployeeWorkSession> RepairOrderAmendmentServiceEmployeeWorkSessions { get; set; }

   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Marker).Assembly);

        OnModelCreatingPartial(modelBuilder);
   }
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
