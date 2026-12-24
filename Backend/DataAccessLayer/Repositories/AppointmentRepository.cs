using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Models;

namespace DataAccessLayer.Repositories;

public class AppointmentRepository
{
    private readonly AppDbContext _db;

    public AppointmentRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Creates an appointment for an existing customer and vehicle that are linked.
    /// Return values:
    ///  >0 : newly created appointment Id
    ///  -1 : vehicle not found
    ///  -2 : customer not found
    ///  -3 : customer and vehicle are not linked
    ///  0  : general failure
    /// </summary>
    public async Task<int> CreateAppointmentAsync(int customerId, int vehicleId, DateTime dateTime, List<int> complainIds)
    {
        // validate vehicle
        var vehicleExists = await _db.Vehicles.AnyAsync(v => v.Id == vehicleId);
        if (!vehicleExists) return -1;

        // validate customer
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists) return -2;

        // reuse customer repository to validate relation
        var customerRepo = new CustomerRepository(_db);
        var linked = await customerRepo.IsCustomerLinkedToVehicleAsync(customerId, vehicleId);
        if (!linked) return -3;

        // Use a transaction so appointment creation and optional complaint linking are atomic
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var ap = new Appointment
            {
                CustomerId = customerId,
                VehicleId = vehicleId,
                DateTime = dateTime,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Status = 0
            };

            await _db.Appointments.AddAsync(ap);
            await _db.SaveChangesAsync();

            // validate and insert appointment complaint links (at least one required)
            if (complainIds == null || complainIds.Count == 0)
            {
                await tx.RollbackAsync();
                return -4; // complaint not found / invalid
            }

            // validate all complaint ids exist in a single query to avoid N+1
            var distinctIds = complainIds.Distinct().ToList();
            var existingIds = await _db.CustomerComplaints
                .Where(c => distinctIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            if (existingIds.Count != distinctIds.Count)
            {
                await tx.RollbackAsync();
                return -4; // one or more complaints not found
            }

            var apcs = distinctIds.Select(cid => new AppointmentComplaint { AppointmentId = ap.Id, ComplainId = cid }).ToList();
            await _db.AppointmentComplaints.AddRangeAsync(apcs);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();
            return ap.Id;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return 0;
        }
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _db.Appointments.FindAsync(id);
    }

    /// <summary>
    /// Updates appointment core fields and optionally replaces the associated complaint.
    /// Return values:
    ///  1  : success
    /// -1  : appointment not found
    /// -2  : complaint not found
    /// -3  : vehicle not found (when changing vehicle)
    /// -4  : customer and vehicle not linked (when changing vehicle) or complaint not found
    /// -5  : invalid IsActive/date for past appointment
    ///  0  : general/database error
    /// </summary>
    public async Task<int> UpdateAppointmentAsync(int id, DateTime dateTime, byte status, bool isActive, int? vehicleId = null, List<int>? complainIds = null)
    {
        var ap = await _db.Appointments.FindAsync(id);
        if (ap is null) return -1;

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            ap.DateTime = dateTime;
            ap.Status = status;
            // If appointment status changed to Cancelled or Completed, only allow activation
            // when the new appointment date is in the future and caller requested IsActive=true.
            if (status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Cancelled || status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Completed)
            {
                ap.IsActive = false; // force inactive for Cancelled/Completed
            }
            else
            {
                if (dateTime < DateTime.UtcNow)
                {
                    await tx.RollbackAsync();
                    return -5; // cannot set IsActive=true for past date
                }
                ap.IsActive = isActive;
            }

            


            ap.UpdatedAt = DateTime.UtcNow;

            // allow changing vehicle if provided
            if (vehicleId.HasValue && vehicleId.Value != ap.VehicleId)
            {
                // validate vehicle exists
                var vehicleExists = await _db.Vehicles.AnyAsync(v => v.Id == vehicleId.Value);
                if (!vehicleExists)
                {
                    await tx.RollbackAsync();
                    return -3; // vehicle not found
                }

                // validate customer-vehicle link
                var customerRepo = new CustomerRepository(_db);
                var linked = await customerRepo.IsCustomerLinkedToVehicleAsync(ap.CustomerId, vehicleId.Value);
                if (!linked)
                {
                    await tx.RollbackAsync();
                    return -4; // customer and vehicle not linked
                }

                ap.VehicleId = vehicleId.Value;
            }

            _db.Appointments.Update(ap);
            await _db.SaveChangesAsync();

            if (complainIds != null)
            {
                // Replace existing appointment complaints with the provided list (allow empty list to clear)
                // Validate all complaint ids exist in a single query to avoid N+1
                var distinctIds = complainIds.Distinct().ToList();
                var existingIds = await _db.CustomerComplaints
                    .Where(c => distinctIds.Contains(c.Id))
                    .Select(c => c.Id)
                    .ToListAsync();

                if (existingIds.Count != distinctIds.Count)
                {
                    await tx.RollbackAsync();
                    return -2; // one or more complaints not found
                }

                bool doesComplaintsAlreadyLinked = await _db.AppointmentComplaints.AllAsync(ac => ac.AppointmentId == id && distinctIds.Contains(ac.ComplainId));

                if (! doesComplaintsAlreadyLinked)
                {
                    // remove existing links
                    var existingLinks = _db.AppointmentComplaints.Where(ac => ac.AppointmentId == id);
                    _db.AppointmentComplaints.RemoveRange(existingLinks);
                    await _db.SaveChangesAsync();

                    // add new links in bulk
                    var newLinks = distinctIds.Select(cid => new AppointmentComplaint { AppointmentId = id, ComplainId = cid }).ToList();
                    await _db.AppointmentComplaints.AddRangeAsync(newLinks);
                    await _db.SaveChangesAsync();
                }
            }

            await tx.CommitAsync();
            return 1;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return 0;
        }
    }

    public async Task<(List<AppointmentFull> Items, int TotalCount)> GetAppointmentsAsync(int page = 1, int pageSize = 20, byte? status = null, DateTime? date = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        // return both active and inactive appointments by default
        var query = _db.Appointments.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        if (date.HasValue)
        {
            var d = date.Value.Date;
            query = query.Where(a => a.DateTime.Date == d);
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.DateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AppointmentFull
            {
                Id = a.Id,
                DateTime = a.DateTime,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                IsActive = a.IsActive,
                Status = a.Status,
                Customer = _db.Customers
                    .Where(c => c.Id == a.CustomerId)
                    .Select(c => new CustomerInfo { Id = c.Id, FirstName = c.FirstName, LastName = c.LastName, PhoneNumber = c.PhoneNumber })
                    .FirstOrDefault(),
                Vehicle = _db.Vehicles
                    .Where(v => v.Id == a.VehicleId)
                    .Select(v => new VehicleInfo { Id = v.Id, PlateNumber = v.PlateNumber, Year = v.Year, Make = v.Company.CompanyName, Model = v.Model.ModelName })
                    .FirstOrDefault(),
                Complaints = a.AppointmentComplaints
                    .Select(ac => new ComplaintInfo { Id = ac.Complain.Id, Name = ac.Complain.Name })
                    .ToList()
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<(List<AppointmentFull> Items, int TotalCount, int TotalAll, int Confirmed, int Cancelled, int Completed)> SearchAppointmentsAsync(string? searchTerm, int page = 1, int pageSize = 20, byte? status = null, DateTime? date = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        // include both active and inactive appointments by default
        var baseQuery = _db.Appointments.AsNoTracking().AsQueryable();

        if (date.HasValue)
        {
            var d = date.Value.Date;
            baseQuery = baseQuery.Where(a => a.DateTime.Date == d);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var t = searchTerm.Trim();
            baseQuery = baseQuery.Where(a =>
                _db.Customers.Any(c => c.Id == a.CustomerId && (c.FirstName.Contains(t) || c.LastName.Contains(t)))
                || _db.Vehicles.Any(v => v.Id == a.VehicleId && v.PlateNumber.Contains(t))
            );
        }

        // counts across all statuses for the given search/date
        var totalAll = await baseQuery.CountAsync();
        var confirmed = await baseQuery.Where(a => a.Status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Confirmed).CountAsync();
        var cancelled = await baseQuery.Where(a => a.Status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Cancelled).CountAsync();
        var completed = await baseQuery.Where(a => a.Status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Completed).CountAsync();

        // now apply optional status filter for the paged items
        var itemsQuery = baseQuery;
        if (status.HasValue)
            itemsQuery = itemsQuery.Where(a => a.Status == status.Value);

        var total = await itemsQuery.CountAsync();

        var items = await itemsQuery
            .OrderByDescending(a => a.DateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AppointmentFull
            {
                Id = a.Id,
                DateTime = a.DateTime,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                IsActive = a.IsActive,
                Status = a.Status,
                Customer = _db.Customers
                    .Where(c => c.Id == a.CustomerId)
                    .Select(c => new CustomerInfo { Id = c.Id, FirstName = c.FirstName, LastName = c.LastName, PhoneNumber = c.PhoneNumber })
                    .FirstOrDefault(),
                Vehicle = _db.Vehicles
                    .Where(v => v.Id == a.VehicleId)
                    .Select(v => new VehicleInfo { Id = v.Id, PlateNumber = v.PlateNumber, Year = v.Year, Make = v.Company.CompanyName, Model = v.Model.ModelName })
                    .FirstOrDefault(),
                Complaints = a.AppointmentComplaints
                    .Select(ac => new ComplaintInfo { Id = ac.Complain.Id, Name = ac.Complain.Name })
                    .ToList()
            })
            .ToListAsync();

        return (items, total, totalAll, confirmed, cancelled, completed);
    }

    public async Task<(int Total, int Confirmed, int Cancelled, int Completed)> CountBreakdownAsync(string? searchTerm, DateTime? date = null)
    {
        var query = _db.Appointments.AsNoTracking().AsQueryable();

        if (date.HasValue)
        {
            var d = date.Value.Date;
            query = query.Where(a => a.DateTime.Date == d);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var t = searchTerm.Trim();
            query = query.Where(a =>
                _db.Customers.Any(c => c.Id == a.CustomerId && (c.FirstName.Contains(t) || c.LastName.Contains(t)))
                || _db.Vehicles.Any(v => v.Id == a.VehicleId && v.PlateNumber.Contains(t))
            );
        }

        var total = await query.CountAsync();
        var confirmed = await query.Where(a => a.Status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Confirmed).CountAsync();
        var cancelled = await query.Where(a => a.Status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Cancelled).CountAsync();
        var completed = await query.Where(a => a.Status == (byte)Shared.Enums.AppointmentStatusEnum.enStatus.Completed).CountAsync();

        return (total, confirmed, cancelled, completed);
    }
}
