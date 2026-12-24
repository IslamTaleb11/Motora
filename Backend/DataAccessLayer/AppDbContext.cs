using System;
using System.Collections.Generic;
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
        modelBuilder.Entity<RepairOrderServiceEmployee>(entity =>
        {
            entity.ToTable("RepairOrderServiceEmployees");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.RepairOrderServiceId, e.EmployeeId }, "UQ_RepairOrderServiceEmployees_Service_Employee").IsUnique();

            entity.Property(e => e.CompensationRate).HasColumnType("decimal(18,2)");
            entity.Property(e => e.AllocatedStandardLaborHours).HasColumnType("decimal(5,2)").HasDefaultValue(0m);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.WorkStatus).HasDefaultValue((byte)1);

            entity.HasOne(d => d.Employee).WithMany(p => p.RepairOrderServiceEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployees_Employees");

            entity.HasOne(d => d.RepairOrderService).WithMany(p => p.RepairOrderServiceEmployees)
                .HasForeignKey(d => d.RepairOrderServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployees_RepairOrderServices");

            entity.HasCheckConstraint("CK_RepairOrderServiceEmployees_CompensationRate", "[CompensationRate] > 0");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployees_CompensationType", "[CompensationType] IN (1, 2, 3)");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployees_WorkStatus", "[WorkStatus] IN (1, 2, 3, 4)");
        });

        modelBuilder.Entity<RepairOrderAmendment>(entity =>
        {
            entity.HasIndex(e => e.RepairOrderId, "IX_RepairOrderAmendments_RepairOrderId");
            entity.Property(e => e.Reason).HasColumnType("tinyint");
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status)
                .HasConversion<byte>()
                .HasColumnType("tinyint");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)");
            entity.HasCheckConstraint("CK_RepairOrderAmendments_Status", "[Status] IN (1, 2, 3)");
            entity.HasCheckConstraint("CK_RepairOrderAmendments_TotalAmount", "[TotalAmount] >= 0");

            entity.HasOne(e => e.RepairOrder).WithMany(e => e.RepairOrderAmendments)
                .HasForeignKey(e => e.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendments_RepairOrders");
        });

        modelBuilder.Entity<RepairOrderAmendmentPart>(entity =>
        {
            entity.HasIndex(e => e.AmendmentId, "IX_RepairOrderAmendmentParts_AmendmentId");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentParts_Quantity", "[Quantity] > 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentParts_UnitPrice", "[UnitPrice] >= 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentParts_TotalPrice", "[TotalPrice] >= 0");
            entity.HasOne(e => e.Amendment).WithMany(e => e.Parts)
                .HasForeignKey(e => e.AmendmentId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentParts_Amendments");
            entity.HasOne(e => e.Part).WithMany(e => e.RepairOrderAmendmentParts)
                .HasForeignKey(e => e.PartId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentParts_Parts");
        });

        modelBuilder.Entity<RepairOrderAmendmentService>(entity =>
        {
            entity.HasIndex(e => e.AmendmentId, "IX_RepairOrderAmendmentServices_AmendmentId");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServices_Quantity", "[Quantity] > 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServices_UnitPrice", "[UnitPrice] >= 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServices_TotalPrice", "[TotalPrice] >= 0");
            entity.HasOne(e => e.Amendment).WithMany(e => e.Services)
                .HasForeignKey(e => e.AmendmentId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServices_Amendments");
            entity.HasOne(e => e.Service).WithMany(e => e.RepairOrderAmendmentServices)
                .HasForeignKey(e => e.ServiceId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServices_Services");
        });

        modelBuilder.Entity<RepairOrderAmendmentServiceEmployee>(entity =>
        {
            entity.HasIndex(e => new { e.RepairOrderAmendmentServiceId, e.EmployeeId }, "UX_RepairOrderAmendmentServiceEmployees_Service_Employee").IsUnique();
            entity.Property(e => e.CompensationRate).HasColumnType("decimal(10,2)");
            entity.Property(e => e.AllocatedStandardLaborHours).HasColumnType("decimal(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.WorkStatus).HasColumnType("tinyint").HasDefaultValue((byte)1);
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_AllocatedHours", "[AllocatedStandardLaborHours] >= 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_CompensationRate", "[CompensationRate] > 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_CompensationType", "[CompensationType] IN (1, 2, 3)");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_WorkStatus", "[WorkStatus] IN (1, 2, 3, 4)");
            entity.HasOne(e => e.AmendmentService).WithMany(e => e.Employees)
                .HasForeignKey(e => e.RepairOrderAmendmentServiceId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployees_AmendmentServices");
            entity.HasOne(e => e.Employee).WithMany(e => e.RepairOrderAmendmentServiceEmployees)
                .HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployees_Employees");
        });

        modelBuilder.Entity<RepairOrderAmendmentServiceEmployeeAdditionalHour>(entity =>
        {
            entity.HasIndex(e => e.RepairOrderAmendmentServiceEmployeeId, "IX_AmendmentAdditionalHoursRequests_Assignment");
            entity.Property(e => e.RequestedHours).HasColumnType("decimal(10,2)");
            entity.Property(e => e.ApprovedHours).HasColumnType("decimal(5,2)");
            entity.Property(e => e.Reason).HasColumnType("tinyint");
            entity.Property(e => e.Status).HasColumnType("tinyint").HasDefaultValue((byte)0);
            entity.Property(e => e.ReviewNotes).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.ReviewedAt).HasColumnType("datetime2(7)");
            entity.HasOne(e => e.AmendmentServiceEmployee).WithMany(e => e.AdditionalHours)
                .HasForeignKey(e => e.RepairOrderAmendmentServiceEmployeeId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmendmentAdditionalHoursRequests_AmendmentServiceEmployees");
            entity.HasOne(e => e.CreatedBy).WithMany(e => e.CreatedAmendmentAdditionalHours)
                .HasForeignKey(e => e.CreatedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmendmentAdditionalHoursRequests_CreatedBy");
            entity.HasOne(e => e.ReviewedBy).WithMany(e => e.ReviewedAmendmentAdditionalHours)
                .HasForeignKey(e => e.ReviewedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmendmentAdditionalHoursRequests_ReviewedBy");
        });

        modelBuilder.Entity<RepairOrderAmendmentServiceEmployeeWorkSession>(entity =>
        {
            entity.HasIndex(e => e.RepairOrderAmendmentServiceEmployeeId, "UX_RepairOrderAmendmentServiceEmployeeWorkSessions_Active")
                .IsUnique()
                .HasFilter("[EndedAt] IS NULL");
            entity.Property(e => e.StartedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.EndedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").HasDefaultValueSql("GETUTCDATE()");
            entity.HasOne(e => e.AmendmentServiceEmployee).WithMany(e => e.WorkSessions)
                .HasForeignKey(e => e.RepairOrderAmendmentServiceEmployeeId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployeeWorkSessions_Employees");
            entity.HasOne(e => e.StartedBy).WithMany(e => e.StartedAmendmentWorkSessions)
                .HasForeignKey(e => e.StartedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployeeWorkSessions_StartedBy");
            entity.HasOne(e => e.EndedBy).WithMany(e => e.EndedAmendmentWorkSessions)
                .HasForeignKey(e => e.EndedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployeeWorkSessions_EndedBy");
        });

        modelBuilder.Entity<RepairOrderServiceEmployeeWorkSession>(entity =>
        {
            entity.ToTable("RepairOrderServiceEmployeeWorkSessions");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.StartedAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.EndedAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.StartedBy).WithMany()
                .HasForeignKey(d => d.StartedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeWorkSessions_StartedBy");

            entity.HasOne(d => d.EndedBy).WithMany()
                .HasForeignKey(d => d.EndedById)
                .HasConstraintName("FK_RepairOrderServiceEmployeeWorkSessions_EndedBy");

            entity.HasOne(d => d.RepairOrderServiceEmployee).WithMany(p => p.WorkSessions)
                .HasForeignKey(d => d.RepairOrderServiceEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeWorkSessions_Assignment");

            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeWorkSessions_Time", "[EndedAt] IS NULL OR [EndedAt] > [StartedAt]");
            
        });

        modelBuilder.Entity<RepairOrderServiceEmployeeAdditionalHour>(entity =>
        {
            entity.ToTable("RepairOrderServiceEmployeeAdditionalHours");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.RequestedHours).HasColumnType("decimal(5,2)");
            entity.Property(e => e.ApprovedHours).HasColumnType("decimal(10,2)").IsRequired(false);
            entity.Property(e => e.Status).HasDefaultValue((byte)1);
            entity.Property(e => e.Reason).HasColumnType("tinyint");
            entity.Property(e => e.ReviewNotes).HasMaxLength(500);
            entity.Property(e => e.RequestedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.ReviewedAt).HasColumnType("datetime2(0)");

            entity.HasOne(d => d.RequestedBy).WithMany()
                .HasForeignKey(d => d.RequestedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeAdditionalHours_RequestedBy");

            entity.HasOne(d => d.ReviewedBy).WithMany()
                .HasForeignKey(d => d.ReviewedById)
                .HasConstraintName("FK_RepairOrderServiceEmployeeAdditionalHours_ReviewedBy");

            entity.HasOne(d => d.RepairOrderServiceEmployee).WithMany(p => p.AdditionalHours)
                .HasForeignKey(d => d.RepairOrderServiceEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeAdditionalHours_Assignment");

            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeAdditionalHours_RequestedHours", "[RequestedHours] > 0");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeAdditionalHours_ApprovedHours", "[ApprovedHours] >= 0 AND [ApprovedHours] <= [RequestedHours]");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeAdditionalHours_Status", "[Status] IN (1, 2, 3, 4)");
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasIndex(e => e.CustomerId, "IX_Appointments_CustomerId");

            entity.HasIndex(e => e.VehicleId, "IX_Appointments_VehicleId");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DateTime).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Status).HasDefaultValue((byte)0);
        });

        modelBuilder.Entity<AppointmentComplaint>(entity =>
        {
            entity.HasIndex(e => new { e.AppointmentId, e.ComplainId }, "UQ_AppointmentComplaints_Appointment_Complaint").IsUnique();

            entity.HasOne(d => d.Appointment).WithMany(p => p.AppointmentComplaints)
                .HasForeignKey(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppointmentComplaints_Appointments");

            entity.HasOne(d => d.Complain).WithMany(p => p.AppointmentComplaints)
                .HasForeignKey(d => d.ComplainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppointmentComplaints_CustomerComplaints");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(e => e.CustomerCode, "UQ_Customers_CustomerCode").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "UQ_Customers_PhoneNumber").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.LastName).HasMaxLength(255);
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.SecondaryPhoneNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CustomerComplaint>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_CustomerComplaints_Name").IsUnique();

            entity.Property(e => e.Description).HasColumnType("ntext");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<CustomerVehicle>(entity =>
        {
            entity.HasIndex(e => new { e.CustomerId, e.VehicleId }, "UQ_CustomerVehicles_Customer_Vehicle").IsUnique();

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerVehicles)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerVehicles_Customers");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.CustomerVehicles)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerVehicles_Vehicles");
        });

        modelBuilder.Entity<VehicleFuel>(entity =>
        {
            // composite primary key for the join table
            entity.HasKey(e => new { e.VehicleId, e.FuelTypeId });

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VehicleFuels_Vehicles");

            entity.HasOne(d => d.FuelType).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.FuelTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuels_FuelTypes");

            entity.Property(e => e.IsPrimary);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Employees_UserId").IsUnique();

            entity.HasOne(d => d.Role).WithMany(p => p.Employees)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employees_Roles");

            entity.HasOne(d => d.User).WithOne(p => p.Employee)
                .HasForeignKey<Employee>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employees_Users");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.ToTable("Payrolls", t =>
            {
                t.HasCheckConstraint("CK_Payrolls_Period", "[PeriodStart] <= [PeriodEnd]");
                t.HasCheckConstraint("CK_Payrolls_Status", "[Status] IN (1, 2)");
            });

            entity.HasIndex(e => e.PayrollNumber, "UQ_Payrolls_PayrollNumber").IsUnique();
            entity.HasIndex(e => new { e.PeriodStart, e.PeriodEnd }, "UQ_Payrolls_Period").IsUnique();

            entity.Property(e => e.PayrollNumber).HasMaxLength(50);
            entity.Property(e => e.PeriodStart).HasColumnType("date");
            entity.Property(e => e.PeriodEnd).HasColumnType("date");
            entity.Property(e => e.Status)
                .HasColumnType("tinyint")
                .HasDefaultValue((byte)PayrollStatus.Draft);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.FinalizedAt).HasColumnType("datetime2");
        });

        modelBuilder.Entity<PayrollDetail>(entity =>
        {
            entity.ToTable("PayrollDetails", t => t.HasCheckConstraint(
                "CK_PayrollDetails_Amounts",
                "[RepairEarnings] >= 0 AND [MonthlySalary] >= 0 AND [Bonuses] >= 0 AND [Deductions] >= 0 AND [NetAmount] >= 0 AND [NetAmount] = [RepairEarnings] + [MonthlySalary] + [Bonuses] - [Deductions]"));

            entity.HasIndex(e => new { e.PayrollId, e.EmployeeId }, "UQ_PayrollDetails_Payroll_Employee").IsUnique();

            entity.Property(e => e.RepairEarnings)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.MonthlySalary)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.Bonuses)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.Deductions)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.NetAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status)
                .HasColumnType("tinyint")
                .HasDefaultValue(PayrollDetailStatus.Unpaid);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.Payroll).WithMany(p => p.PayrollDetails)
                .HasForeignKey(d => d.PayrollId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollDetails_Payrolls");

            entity.HasOne(d => d.Employee).WithMany(p => p.PayrollDetails)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollDetails_Employees");
        });

        modelBuilder.Entity<EmployeePayment>(entity =>
        {
            entity.ToTable("EmployeePayments", t => t.HasCheckConstraint("CK_EmployeePayments_Amount", "[Amount] > 0"));

            entity.HasIndex(e => e.PayrollDetailId, "UQ_EmployeePayments_PayrollDetail").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime2");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.PayrollDetail).WithOne(p => p.EmployeePayment)
                .HasForeignKey<EmployeePayment>(d => d.PayrollDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePayments_PayrollDetails");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.EmployeePayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePayments_PaymentMethods");

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.CreatedEmployeePayments)
                .HasForeignKey(d => d.CreatedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePayments_Employees");
        });

        modelBuilder.Entity<EmployeeCompensation>(entity =>
        {
            entity.ToTable("EmployeeCompensations");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.CompensationType)
                .HasColumnType("tinyint");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeCompensations)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeCompensations_Employees");
        });

        modelBuilder.Entity<GeneralSetting>(entity =>
        {
            entity.Property(e => e.PaymentPeriodByDays).HasDefaultValue(30);
            entity.Property(e => e.TimeZoneId)
                .HasMaxLength(100)
                .HasColumnName("TimeZoneId")
                .HasDefaultValue("Africa/Algiers");
            entity.Property(e => e.DateFormat)
                .HasMaxLength(20)
                .HasColumnName("DateFormat")
                .HasDefaultValue("dd/MM/yyyy");
            entity.Property(e => e.TimeFormat)
                .HasMaxLength(5)
                .HasColumnName("TimeFormat")
                .HasDefaultValue("24h");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .HasColumnName("CurrencyCode")
                .HasDefaultValue("USD");
            entity.Property(e => e.DistanceUnit)
                .HasMaxLength(2)
                .HasColumnName("DistanceUnit")
                .HasDefaultValue("km");
        });

        modelBuilder.Entity<InspectionItem>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_InspectionItems_Name").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Part>(entity =>
        {
            entity.HasIndex(e => e.Sku, "UQ_Parts_SKU").IsUnique();

            entity.Property(e => e.Barcode).HasMaxLength(255);
            entity.Property(e => e.CostPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("ntext");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.SellingPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Sku)
                .HasMaxLength(255)
                .HasColumnName("SKU");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Brand).WithMany(p => p.Parts)
                .HasForeignKey(d => d.BrandId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parts_PartBrands");

            entity.HasOne(d => d.Category).WithMany(p => p.Parts)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parts_PartCategories");
        });

        modelBuilder.Entity<PartBrand>(entity =>
        {
            entity.HasIndex(e => e.Name, "IX_PartBrands_Name_Active").IsUnique().HasFilter("[IsActive] = 1");

            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<PartCategory>(entity =>
        {
            entity.HasIndex(e => e.Name, "IX_PartCategories_Name_Active").IsUnique().HasFilter("[IsActive] = 1");

            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<PartsPurchase>(entity =>
        {
            entity.HasIndex(e => e.PurchaseNumber, "UQ_PartsPurchases_PurchaseNumber").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");
            entity.Property(e => e.PurchaseNumber).HasMaxLength(255);
            // The deployed PartsPurchases table stores Status as tinyint and
            // PaymentStatus as int; keep each provider mapping aligned with its column.
            entity.Property(e => e.Status).HasConversion<byte>();
            entity.Property(e => e.PaymentStatus).HasConversion<int>();
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PartsPurchases)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PartsPurchases_Suppliers");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.Property(e => e.Address).HasColumnType("ntext");
            entity.Property(e => e.FirstName).HasMaxLength(255);
            entity.Property(e => e.LastName).HasMaxLength(255);
            entity.Property(e => e.Phone)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PurchasesItem>(entity =>
        {
            entity.HasIndex(e => new { e.PurchaseId, e.PartId }, "UQ_PurchasesItems_Purchase_Part").IsUnique();

            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Part).WithMany(p => p.PurchasesItems)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchasesItems_Parts");

            entity.HasOne(d => d.Purchase).WithMany(p => p.PurchasesItems)
                .HasForeignKey(d => d.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchasesItems_PartsPurchases");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_RefreshTokens_UserId");

            entity.HasIndex(e => e.TokenHash, "IX_RefreshTokens_TokenHash").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedByIp)
                .HasMaxLength(255)
                .HasColumnName("CreatedByIP");
            entity.Property(e => e.DeviceName).HasMaxLength(255);
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime");
            entity.Property(e => e.RevokedAt).HasColumnType("datetime");
            entity.Property(e => e.RevokedByIp)
                .HasMaxLength(255)
                .HasColumnName("RevokedByIP");
            entity.Property(e => e.TokenHash).HasMaxLength(255);

            entity.HasOne(d => d.ReplacedByToken).WithMany(p => p.InverseReplacedByToken)
                .HasForeignKey(d => d.ReplacedByTokenId)
                .HasConstraintName("FK_RefreshTokens_ReplacedByToken");

            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        modelBuilder.Entity<RepairOrder>(entity =>
        {
            entity.HasIndex(e => e.Status, "IX_RepairOrders_Status");

            entity.HasIndex(e => e.OrderNumber, "UQ_RepairOrders_OrderNumber").IsUnique();

            entity.HasIndex(e => e.VehicleInspectionId, "UQ_RepairOrders_VehicleInspectionId").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.VehicleInspection).WithOne(p => p.RepairOrder)
                .HasForeignKey<RepairOrder>(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrders_VehicleInspections");
        });

        modelBuilder.Entity<RepairOrderEmployeeEarning>(entity =>
        {
            entity.ToTable("RepairOrderEmployeeEarnings");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.RepairOrderId, e.EmployeeId },
                "UX_RepairOrderEmployeeEarnings_RepairOrder_Employee").IsUnique();

            entity.Property(e => e.TotalEarnings).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FinalizedAt).HasColumnType("datetime2");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarnings_TotalEarnings",
                "[TotalEarnings] >= 0");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairOrderEmployeeEarnings)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderEmployeeEarnings_RepairOrders");

            entity.HasOne(d => d.Employee).WithMany(p => p.RepairOrderEmployeeEarnings)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderEmployeeEarnings_Employees");
        });

        modelBuilder.Entity<RepairOrderEmployeeEarningDetail>(entity =>
        {
            entity.ToTable("RepairOrderEmployeeEarningDetails");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.RepairOrderEmployeeEarningId,
                "IX_RepairOrderEmployeeEarningDetails_EarningId");

            entity.Property(e => e.EarningType).HasColumnType("tinyint");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Rate).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarningDetails_Quantity",
                "[Quantity] > 0");
            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarningDetails_Rate",
                "[Rate] >= 0");
            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarningDetails_Amount",
                "[Amount] >= 0");

            entity.HasOne(d => d.RepairOrderEmployeeEarning)
                .WithMany(p => p.Details)
                .HasForeignKey(d => d.RepairOrderEmployeeEarningId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderEmployeeEarningDetails_Earnings");
        });

        modelBuilder.Entity<RepairOrderPart>(entity =>
        {
            entity.HasIndex(e => new { e.RepairOrderId, e.PartId }, "UQ_RepairOrderParts_Order_Part").IsUnique();

            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Part).WithMany(p => p.RepairOrderParts)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderParts_Parts");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairOrderParts)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderParts_RepairOrders");
        });

        modelBuilder.Entity<RepairOrderService>(entity =>
        {
            entity.HasIndex(e => new { e.RepairOrderId, e.ServiceId }, "UQ_RepairOrderServices_Order_Service").IsUnique();

            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairOrderServices)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServices_RepairOrders");

            entity.HasOne(d => d.Service).WithMany(p => p.RepairOrderServices)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServices_Services");
        });

        modelBuilder.Entity<RepairOrdersInvoice>(entity =>
        {
            entity.HasIndex(e => e.InvoiceNumber, "UQ_RepairOrdersInvoices_InvoiceNumber").IsUnique();

            entity.HasIndex(e => e.RepairOrderId, "UX_RepairOrdersInvoices_ActiveRepairOrder").IsUnique().HasFilter("[Status] <> 3");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNumber).HasMaxLength(255);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.RepairOrder).WithOne(p => p.RepairOrdersInvoice)
                .HasForeignKey<RepairOrdersInvoice>(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrdersInvoices_RepairOrders");
        });

        modelBuilder.Entity<RepairOrdersPayment>(entity =>
        {
            entity.HasIndex(e => e.InvoiceId, "IX_RepairOrdersPayments_InvoiceId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Invoice).WithMany(p => p.RepairOrdersPayments)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrdersPayments_RepairOrdersInvoices");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Roles_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Services_Name").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StandardLaborHours).HasColumnType("decimal(5, 2)").HasDefaultValue(0m);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(e => e.Address).HasColumnType("ntext");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.Phone)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaxNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<SupplierPart>(entity =>
        {
            entity.HasIndex(e => new { e.SupplierId, e.PartId }, "UQ_SupplierParts_Supplier_Part").IsUnique();

            entity.Property(e => e.SupplierPartNumber).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierParts)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierParts_Suppliers");

            entity.HasOne(d => d.Part).WithMany(p => p.SupplierParts)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierParts_Parts");
        });

        modelBuilder.Entity<User>(entity =>
        {
            // User-to-inspection is not a database relationship. Inspections point
            // to Employee (and Employee points to User), so mapping this inverse
            // navigation would make EF generate a nonexistent VehicleInspections.UserId
            // column in queries against VehicleInspections.
            entity.Ignore(e => e.VehicleInspections);

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.HasIndex(e => e.PersonId, "UQ_Users_PersonId").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.EmailVerifiedAt)
                .HasColumnName("EmailVerifiedAt")
                .HasColumnType("datetime2");
            entity.Property(e => e.EmailVerificationTokenHash)
                .HasMaxLength(255)
                .HasColumnName("EmailVerificationTokenHash");
            entity.Property(e => e.EmailVerificationTokenExpiresAt)
                .HasColumnType("datetime2");

            entity.Property(e => e.PasswordResetTokenHash)
                .HasMaxLength(255)
                .HasColumnName("PasswordResetTokenHash");
            entity.Property(e => e.PasswordResetTokenExpiresAt)
                .HasColumnType("datetime2");

            entity.HasOne(d => d.Person).WithOne(p => p.User)
                .HasForeignKey<User>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_People");

        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(e => e.PlateNumber, "UQ_Vehicles_PlateNumber").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.PlateNumber).HasMaxLength(255);

            entity.HasOne(d => d.Company).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicles_VehicleCompanies");

            entity.HasOne(d => d.Model).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicles_VehicleModels");

            // Fuel types are now stored in VehicleFuels pivot table; remove direct Vehicle->FuelType FK mapping
        });

        modelBuilder.Entity<VehicleCheckIn>(entity =>
        {
            entity.HasIndex(e => e.CustomerId, "IX_VehicleCheckIns_CustomerId");

            entity.HasIndex(e => e.VehicleId, "IX_VehicleCheckIns_VehicleId");

            // Unique only among real appointments: many walk-in check-ins share a NULL AppointmentId.
            entity.HasIndex(e => e.AppointmentId, "UQ_VehicleCheckIns_AppointmentId")
                .IsUnique()
                .HasFilter("[AppointmentId] IS NOT NULL");

            entity.Property(e => e.CheckedInAt).HasColumnType("datetime");
            entity.Property(e => e.CompletedAt).HasColumnType("datetime");
            entity.Property(e => e.FuelLevel).HasColumnType("tinyint");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.Status).HasDefaultValue(0);

            entity.HasOne(d => d.Appointment).WithOne(p => p.VehicleCheckIn)
                .HasForeignKey<VehicleCheckIn>(d => d.AppointmentId)
                .HasConstraintName("FK_VehicleCheckIns_Appointments");

            entity.Property(e => e.CreatedById).HasColumnName("CreatedById");
            entity.Property(e => e.Status).HasColumnName("Status");

            entity.HasOne(d => d.CreatedBy).WithMany()
                .HasForeignKey(d => d.CreatedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckIns_Employees");

            entity.HasOne(d => d.Customer).WithMany(p => p.VehicleCheckIns)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckIns_Customers");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleCheckIns)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckIns_Vehicles");
        });

        modelBuilder.Entity<VehicleCheckInCustomerComplaint>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.VehicleCheckInId, e.CustomerComplaintId }, "UQ_VehicleCheckInCustomerComplaints").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2(7)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.VehicleCheckIn).WithMany(p => p.VehicleCheckInCustomerComplaints)
                .HasForeignKey(d => d.VehicleCheckInId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VehicleCheckInCustomerComplaints_VehicleCheckIns");

            entity.HasOne(d => d.CustomerComplaint).WithMany()
                .HasForeignKey(d => d.CustomerComplaintId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckInCustomerComplaints_CustomerComplaints");
        });

        modelBuilder.Entity<VehicleCompany>(entity =>
        {
            entity.HasIndex(e => e.CompanyName, "UQ_VehicleCompanies_CompanyName").IsUnique();

            entity.Property(e => e.CompanyName).HasMaxLength(255);
        });

        modelBuilder.Entity<VehicleDamageImage>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("ntext");
            entity.Property(e => e.ImagePath).HasMaxLength(1000);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.VehicleCheckIn).WithMany(p => p.VehicleDamageImages)
                .HasForeignKey(d => d.VehicleCheckInId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleDamageImages_VehicleCheckIns");
        });

        modelBuilder.Entity<VehicleInspection>(entity =>
        {
            entity.HasIndex(e => e.MechanicId, "IX_VehicleInspections_MechanicId");

            entity.HasIndex(e => e.VehicleCheckInId, "UQ_VehicleInspections_VehicleCheckInId").IsUnique();

            entity.Property(e => e.GeneralDiagnosis).HasColumnType("ntext");
            entity.Property(e => e.InspectedAt).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.Status).HasColumnType("int");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Mechanic).WithMany(p => p.VehicleInspections)
                .HasForeignKey(d => d.MechanicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspections_Employees");

            entity.HasOne(d => d.VehicleCheckIn).WithOne(p => p.VehicleInspection)
                .HasForeignKey<VehicleInspection>(d => d.VehicleCheckInId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspections_VehicleCheckIns");
        });

        modelBuilder.Entity<VehicleInspectionItem>(entity =>
        {
            entity.HasIndex(e => new { e.VehicleInspectionId, e.InspectionItemId }, "UQ_VehicleInspectionItems_Inspection_Item").IsUnique();

            entity.Property(e => e.Notes).HasColumnType("ntext");

            entity.HasOne(d => d.InspectionItem).WithMany(p => p.VehicleInspectionItems)
                .HasForeignKey(d => d.InspectionItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionItems_InspectionItems");

            entity.HasOne(d => d.VehicleInspection).WithMany(p => p.VehicleInspectionItems)
                .HasForeignKey(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionItems_VehicleInspections");
        });

        modelBuilder.Entity<VehicleInspectionsPart>(entity =>
        {
            entity.HasIndex(e => new { e.VehicleInspectionId, e.PartId }, "UQ_VehicleInspectionsParts_Inspection_Part").IsUnique();

            entity.HasOne(d => d.Part).WithMany(p => p.VehicleInspectionsParts)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsParts_Parts");

            entity.HasOne(d => d.VehicleInspection).WithMany(p => p.VehicleInspectionsParts)
                .HasForeignKey(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsParts_VehicleInspections");
        });

        modelBuilder.Entity<VehicleInspectionsService>(entity =>
        {
            entity.HasIndex(e => new { e.VehicleInspectionId, e.ServiceId }, "UQ_VehicleInspectionsServices_Inspection_Service").IsUnique();

            entity.HasOne(d => d.Service).WithMany(p => p.VehicleInspectionsServices)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsServices_Services");

            entity.HasOne(d => d.VehicleInspection).WithMany(p => p.VehicleInspectionsServices)
                .HasForeignKey(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsServices_VehicleInspections");
        });

        modelBuilder.Entity<VehicleModel>(entity =>
        {
            entity.HasIndex(e => new { e.CompanyId, e.ModelName }, "UQ_VehicleModels_Company_Model").IsUnique();

            entity.Property(e => e.ModelName).HasMaxLength(255);
            entity.Property(e => e.TypeId).HasColumnName("vehicleTypeId");

            entity.HasOne(d => d.Company).WithMany(p => p.VehicleModels)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModels_VehicleCompanies");

            entity.HasOne(d => d.Type).WithMany(p => p.VehicleModels)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModels_VehicleTypes");
        });

        modelBuilder.Entity<VehicleType>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(255);
        });
        // VehicleFuel pivot mapping
        modelBuilder.Entity<VehicleFuel>(entity =>
        {
            entity.ToTable("VehicleFuels");
            entity.HasKey(e => new { e.VehicleId, e.FuelTypeId });
            entity.Property(e => e.IsPrimary).HasColumnName("IsPrimary");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VehicleFuels_Vehicles");

            entity.HasOne(d => d.FuelType).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.FuelTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuels_FuelTypes");
        });

        modelBuilder.Entity<VehiclesRepair>(entity =>
        {
            entity.ToTable("VehiclesRepair");

            entity.HasIndex(e => e.RepairOrderId, "UQ_VehiclesRepair_RepairOrderId").IsUnique();

            entity.Property(e => e.EndDateTime).HasColumnType("datetime");
            entity.Property(e => e.StartDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.RepairOrder).WithOne(p => p.VehiclesRepair)
                .HasForeignKey<VehiclesRepair>(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehiclesRepair_RepairOrders");
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasIndex(e => new { e.PartId, e.CreatedAt }, "IX_StockMovements_PartId_CreatedAt");

            entity.HasIndex(e => new { e.ReferenceType, e.ReferenceId }, "IX_StockMovements_Reference");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.MovementType).HasConversion<byte>();
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.ReferenceType)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            entity.HasOne(d => d.Part).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockMovements_Parts");

            entity.HasOne(d => d.CreatedByUser).WithMany()
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_StockMovements_Users");
        });

        modelBuilder.Entity<StockReservation>(entity =>
        {
            entity.ToTable("StockReservations");
            entity.HasKey(e => e.Id)
                .HasName("PK_StockReservations");

            entity.Property(e => e.Status).HasColumnType("tinyint");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");

            entity.HasCheckConstraint(
                "CK_StockReservations_Reference",
                "([RepairOrderPartId] IS NOT NULL AND [RepairOrderAmendmentPartId] IS NULL) OR ([RepairOrderPartId] IS NULL AND [RepairOrderAmendmentPartId] IS NOT NULL)");
            entity.HasCheckConstraint(
                "CK_StockReservations_Quantity",
                "[Quantity] > 0");
            entity.HasCheckConstraint(
                "CK_StockReservations_Status",
                "[Status] IN (1, 2, 3, 4)");

            entity.HasOne(d => d.Part).WithMany(p => p.StockReservations)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_StockReservations_Parts");

            entity.HasOne(d => d.RepairOrderPart).WithMany(p => p.StockReservations)
                .HasForeignKey(d => d.RepairOrderPartId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_StockReservations_RepairOrderParts");

            entity.HasOne(d => d.RepairOrderAmendmentPart).WithMany(p => p.StockReservations)
                .HasForeignKey(d => d.RepairOrderAmendmentPartId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_StockReservations_RepairOrderAmendmentParts");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_PaymentMethods_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2");
        });

        modelBuilder.Entity<PaymentRefund>(entity =>
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.RefundDate).HasColumnType("datetime2(7)");

            entity.HasOne(d => d.RepairOrdersPayment).WithMany(p => p.PaymentRefunds)
                .HasForeignKey(d => d.RepairOrdersPaymentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentRefunds_RepairOrdersPayments");
        });

        modelBuilder.Entity<OrdersPreInvoicePayment>(entity =>
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PaymentDate).HasColumnType("datetime2(7)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.OrdersPreInvoicePayments)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdersPreInvoicePayments_RepairOrders");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.OrdersPreInvoicePayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdersPreInvoicePayments_PaymentMethods");

            entity.HasOne(d => d.Invoice).WithMany()
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_OrdersPreInvoicePayments_RepairOrdersInvoices");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
