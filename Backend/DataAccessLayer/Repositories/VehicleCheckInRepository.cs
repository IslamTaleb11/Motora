using System.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public class VehicleCheckInRepository
{
    private readonly AppDbContext _db;

    public VehicleCheckInRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<VehicleCheckIn> Items, int TotalCount)> GetCheckInsAsync(
        int page, int pageSize, Shared.Enums.CheckInStatusEnum.enStatus? status = null,
        int? intakeType = null, int? advisorId = null, DateTime? date = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var query = _db.VehicleCheckIns.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == (int)status.Value);

        if (intakeType.HasValue)
        {
            if (intakeType.Value == 0)
                query = query.Where(c => c.AppointmentId != null);
            else
                query = query.Where(c => c.AppointmentId == null);
        }

        if (advisorId.HasValue)
            query = query.Where(c => c.CreatedById == advisorId.Value);

        if (date.HasValue)
        {
            var d = date.Value.Date;
            query = query.Where(c => c.CheckedInAt.Date == d);
        }

        var total = await query.CountAsync();

        var items = await query
        .Include(c => c.Vehicle).ThenInclude(v => v.Company)
        .Include(c => c.Vehicle).ThenInclude(v => v.Model)
        .Include(c => c.Customer)
        .Include(c => c.VehicleCheckInCustomerComplaints)
        .Include(c => c.VehicleDamageImages)
        .Include(c => c.CreatedBy).ThenInclude(e => e.User).ThenInclude(u => u.Person)
        .OrderByDescending(c => c.CheckedInAt)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        return (items, total);
    }

    public async Task<(List<VehicleCheckIn> Items, int TotalCount)> SearchCheckInsAsync(
        string searchTerm, int page, int pageSize,
        Shared.Enums.CheckInStatusEnum.enStatus? status = null,
        int? intakeType = null, int? advisorId = null, DateTime? date = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var query = _db.VehicleCheckIns.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(c => c.Status == (int)status.Value);

        if (intakeType.HasValue)
        {
            if (intakeType.Value == 0)
                query = query.Where(c => c.AppointmentId != null);
            else
                query = query.Where(c => c.AppointmentId == null);
        }

        if (advisorId.HasValue)
            query = query.Where(c => c.CreatedById == advisorId.Value);

        if (date.HasValue)
        {
            var d = date.Value.Date;
            query = query.Where(c => c.CheckedInAt.Date == d);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var t = searchTerm.Trim().ToLower();
            query = query.Where(c =>
                _db.Customers.Any(cust => cust.Id == c.CustomerId &&
                    ((cust.FirstName ?? "").ToLower().Contains(t) ||
                     (cust.LastName ?? "").ToLower().Contains(t) ||
                     (cust.PhoneNumber ?? "").ToLower().Contains(t))) ||
                _db.Vehicles.Any(v => v.Id == c.VehicleId &&
                    (v.PlateNumber ?? "").ToLower().Contains(t))
            );
        }

        var total = await query.CountAsync();

        var items = await query
            .Include(c => c.Vehicle).ThenInclude(v => v.Company)
            .Include(c => c.Vehicle).ThenInclude(v => v.Model)
            .Include(c => c.Customer)
            .Include(c => c.VehicleCheckInCustomerComplaints)
            .Include(c => c.VehicleDamageImages)
            .OrderByDescending(c => c.CheckedInAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<int> CreateCheckInAsync(int? appointmentId, int vehicleId, int customerId,
        byte fuelLevel, string? notes, DateTime checkInAt, int createdById, List<int>? complaintIds = null)
    {
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // Validate vehicle exists
            var vehicleExists = await _db.Vehicles.AnyAsync(v => v.Id == vehicleId);
            if (!vehicleExists) return -1;

            // Validate customer exists
            var customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists) return -2;

            // Validate customer-vehicle link
            var linked = await _db.CustomerVehicles.AnyAsync(cv => cv.CustomerId == customerId && cv.VehicleId == vehicleId);
            if (!linked) return -3;

            // Validate appointment if provided
            if (appointmentId.HasValue)
            {
                var appointment = await _db.Appointments.FindAsync(appointmentId.Value);
                if (appointment == null) return -4;
                if (appointment.CustomerId != customerId || appointment.VehicleId != vehicleId) return -5;

                // An appointment can only be checked in once.
                var alreadyCheckedIn = await _db.VehicleCheckIns
                    .AnyAsync(vc => vc.AppointmentId == appointmentId.Value);
                if (alreadyCheckedIn) return -8;
            }
            else
            {
                // If no appointment, complaint IDs are required
                if (complaintIds == null || complaintIds.Count == 0)
                    return -6;

                // Validate all complaint ids exist
                var distinctIds = complaintIds.Distinct().ToList();
                var existingIds = await _db.CustomerComplaints
                    .Where(c => distinctIds.Contains(c.Id))
                    .Select(c => c.Id)
                    .ToListAsync();
                if (existingIds.Count != distinctIds.Count)
                    return -7;
            }

            var checkIn = new VehicleCheckIn
            {
                AppointmentId = appointmentId,
                VehicleId = vehicleId,
                CustomerId = customerId,
                FuelLevel = fuelLevel,
                Notes = notes,
                CheckedInAt = checkInAt,
                CreatedById = createdById,
                Status = (int)Shared.Enums.CheckInStatusEnum.enStatus.Awaiting
            };

            await _db.VehicleCheckIns.AddAsync(checkIn);
            await _db.SaveChangesAsync();

            // If no appointment, link customer complaints via pivot table
            if (!appointmentId.HasValue && complaintIds != null && complaintIds.Count > 0)
            {
                var distinctIds = complaintIds.Distinct().ToList();
                var links = distinctIds.Select(cid => new VehicleCheckInCustomerComplaint
                {
                    VehicleCheckInId = checkIn.Id,
                    CustomerComplaintId = cid
                }).ToList();
                await _db.VehicleCheckInCustomerComplaints.AddRangeAsync(links);
                await _db.SaveChangesAsync();
            }

            await tx.CommitAsync();
            return checkIn.Id;
        }
        catch (DbUpdateException ex) when (IsAppointmentUniqueViolation(ex))
        {
            try { await tx.RollbackAsync(); } catch { }
            return -8;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return 0;
        }
    }

    public async Task<int> UpdateCheckInAsync(int id, int? appointmentId, int vehicleId, int customerId,
        byte fuelLevel, string? notes, DateTime checkInAt, int status, List<int>? complaintIds = null)
    {
        var checkIn = await _db.VehicleCheckIns.FindAsync(id);
        if (checkIn is null) return -1;

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // Validate vehicle exists
            var vehicleExists = await _db.Vehicles.AnyAsync(v => v.Id == vehicleId);
            if (!vehicleExists) return -3;

            // Validate customer exists
            var customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists) return -2;

            // Validate customer-vehicle link
            var linked = await _db.CustomerVehicles.AnyAsync(cv => cv.CustomerId == customerId && cv.VehicleId == vehicleId);
            if (!linked) return -4;

            // Validate appointment if provided
            if (appointmentId.HasValue)
            {
                var appointment = await _db.Appointments.FindAsync(appointmentId.Value);
                if (appointment == null) return -5;
                if (appointment.CustomerId != customerId || appointment.VehicleId != vehicleId) return -6;

                // The appointment may not already belong to a different check-in.
                var takenByOther = await _db.VehicleCheckIns
                    .AnyAsync(vc => vc.Id != id && vc.AppointmentId == appointmentId.Value);
                if (takenByOther) return -8;
            }

            checkIn.AppointmentId = appointmentId;
            checkIn.VehicleId = vehicleId;
            checkIn.CustomerId = customerId;
            checkIn.FuelLevel = fuelLevel;
            checkIn.Notes = notes;
            checkIn.CheckedInAt = checkInAt;
            checkIn.Status = status;

            var completedStatus = (int)Shared.Enums.CheckInStatusEnum.enStatus.Completed;
            if (status == completedStatus)
            {
                // Record when it was completed; keep the original timestamp
                // if it was already completed before this update.
                checkIn.CompletedAt ??= DateTime.UtcNow;
            }
            else
            {
                checkIn.CompletedAt = null;
            }

            _db.VehicleCheckIns.Update(checkIn);
            await _db.SaveChangesAsync();

            // Update complaints if no appointment
            if (!appointmentId.HasValue)
            {
                // Remove existing complaint links
                var existingLinks = _db.VehicleCheckInCustomerComplaints.Where(vcc => vcc.VehicleCheckInId == id);
                _db.VehicleCheckInCustomerComplaints.RemoveRange(existingLinks);
                await _db.SaveChangesAsync();

                if (complaintIds != null && complaintIds.Count > 0)
                {
                    var distinctIds = complaintIds.Distinct().ToList();
                    var existingIds = await _db.CustomerComplaints
                        .Where(c => distinctIds.Contains(c.Id))
                        .Select(c => c.Id)
                        .ToListAsync();
                    if (existingIds.Count != distinctIds.Count)
                    {
                        await tx.RollbackAsync();
                        return -7;
                    }

                    var links = distinctIds.Select(cid => new VehicleCheckInCustomerComplaint
                    {
                        VehicleCheckInId = id,
                        CustomerComplaintId = cid
                    }).ToList();
                    await _db.VehicleCheckInCustomerComplaints.AddRangeAsync(links);
                    await _db.SaveChangesAsync();
                }
            }

            await tx.CommitAsync();
            return 1;
        }
        catch (DbUpdateException ex) when (IsAppointmentUniqueViolation(ex))
        {
            try { await tx.RollbackAsync(); } catch { }
            return -8;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return 0;
        }
    }

    // True when the failure is the one-check-in-per-appointment unique index (error 2627).
    private static bool IsAppointmentUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && sql.Number == 2627
            && sql.Message.Contains("UQ_VehicleCheckIns_AppointmentId", StringComparison.OrdinalIgnoreCase);
    }

    // Appointment ids that already have a check-in (used to hide them from the picker).
    public async Task<List<int>> GetUsedAppointmentIdsAsync()
    {
        return await _db.VehicleCheckIns
            .Where(c => c.AppointmentId != null)
            .Select(c => c.AppointmentId!.Value)
            .ToListAsync();
    }

    public async Task<bool> CheckInExistsAsync(int checkInId)
    {
        return await _db.VehicleCheckIns.AnyAsync(c => c.Id == checkInId);
    }

    public async Task<CheckInStatusEnum.enStatus?> GetStatusByIdAsync(int checkInId)
    {
        var status = await _db.VehicleCheckIns
            .Where(c => c.Id == checkInId)
            .Select(c => (int?)c.Status)
            .FirstOrDefaultAsync();

        return status.HasValue ? (CheckInStatusEnum.enStatus)status.Value : null;
    }

    public async Task<VehicleCheckIn?> GetCheckInByIdAsync(int id)
    {
        return await _db.VehicleCheckIns
            .AsNoTracking()
            .Include(c => c.Vehicle).ThenInclude(v => v.Company)
            .Include(c => c.Vehicle).ThenInclude(v => v.Model)
            .Include(c => c.Customer)
            .Include(c => c.VehicleCheckInCustomerComplaints)
            .Include(c => c.VehicleDamageImages)
            .Include(c => c.CreatedBy).ThenInclude(e => e.User).ThenInclude(u => u.Person)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<VehicleDamageImage>> GetDamageImagesAsync(int checkInId)
    {
        return await _db.VehicleDamageImages
            .AsNoTracking()
            .Where(i => i.VehicleCheckInId == checkInId)
            .OrderBy(i => i.Id)
            .ToListAsync();
    }

    // Returns the new image id, or -1 when the check-in does not exist (including a concurrent delete).
    public async Task<int> AddDamageImageAsync(int checkInId, string imagePath, string? description)
    {
        // Serializable keeps the existence check and the insert in one atomic step: with the default
        // isolation another session could remove the check-in in between and leave an orphan image row.
        using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var checkInExists = await _db.VehicleCheckIns.AnyAsync(c => c.Id == checkInId);
            if (!checkInExists) return -1;

            var image = new VehicleDamageImage
            {
                VehicleCheckInId = checkInId,
                ImagePath = imagePath,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            await _db.VehicleDamageImages.AddAsync(image);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();
            return image.Id;
        }
        catch (DbUpdateException)
        {
            // FK violation: the check-in disappeared between the existence check and the insert.
            try { await tx.RollbackAsync(); } catch { }
            return -1;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return 0;
        }
    }

    // Removes the row and returns the blob path it stored, so the caller can delete the blob once the
    // row is gone. Returns null when the image does not exist for this check-in or was already deleted.
    public async Task<string?> DeleteDamageImageAsync(int imageId, int checkInId)
    {
        var image = await _db.VehicleDamageImages
            .FirstOrDefaultAsync(i => i.Id == imageId && i.VehicleCheckInId == checkInId);
        if (image == null) return null;

        var imagePath = image.ImagePath;

        _db.VehicleDamageImages.Remove(image);
        try
        {
            // SaveChanges runs this single DELETE in its own transaction; no explicit one is needed.
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request deleted the row first, so there is nothing left to clean up. Drop the
            // failed delete so a later SaveChanges in this scope cannot retry it.
            _db.Entry(image).State = EntityState.Detached;
            return null;
        }

        return imagePath;
    }

    public async Task<Vehicle?> GetVehicleAsync(int vehicleId)
    {
        return await _db.Vehicles
            .Include(v => v.Company)
            .Include(v => v.Model)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == vehicleId);
    }

    public async Task<Customer?> GetCustomerAsync(int customerId)
    {
        return await _db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == customerId);
    }

    public async Task<string?> GetAdvisorNameAsync(int employeeId)
    {
        return null;
    }

    public async Task<(int TotalCheckIns, int TodayCheckIns, int AwaitingCheckIns, int CompletedToday)> GetStatsAsync(
        DateTime todayStartUtc, DateTime tomorrowStartUtc)
    {
        var today = todayStartUtc;
        var tomorrow = tomorrowStartUtc;

        var totalCheckIns = await _db.VehicleCheckIns.CountAsync();
        var todayCheckIns = await _db.VehicleCheckIns.CountAsync(c => c.CheckedInAt >= today && c.CheckedInAt < tomorrow);
        var awaitingCheckIns = await _db.VehicleCheckIns.CountAsync(c => c.Status == (int)Shared.Enums.CheckInStatusEnum.enStatus.Awaiting);
        var completedToday = await _db.VehicleCheckIns.CountAsync(c =>
            c.Status == (int)Shared.Enums.CheckInStatusEnum.enStatus.Completed
            && c.CompletedAt != null
            && c.CompletedAt >= today
            && c.CompletedAt < tomorrow);

        return (totalCheckIns, todayCheckIns, awaitingCheckIns, completedToday);
    }
}