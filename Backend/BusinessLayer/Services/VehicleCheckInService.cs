using BusinessLayer.DTOs.CheckIns;
using BusinessLayer.Storage;
using DataAccessLayer.Repositories;
using DataAccessLayer.Entities;
using Shared.Enums;

namespace BusinessLayer.Services;

public class VehicleCheckInService
{
    public const int MaxDamageImageBytes = 10 * 1024 * 1024;

    private static readonly Dictionary<string, string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp"
    };

    private static readonly HashSet<string> AllowedImageContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    private readonly VehicleCheckInRepository _repo;
    private readonly EmployeeRepository _employeeRepo;
    private readonly IBlobStorage _storage;
    private readonly GeneralSettingsService _generalSettingsService;

    public VehicleCheckInService(VehicleCheckInRepository repo, EmployeeRepository employeeRepo, IBlobStorage storage, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _employeeRepo = employeeRepo;
        _storage = storage;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<CheckInStatsDTO> GetStatsAsync()
    {
        var localToday = (await _generalSettingsService.ConvertUtcToLocalTimeAsync(DateTime.UtcNow)).Date;
        var settings = await _generalSettingsService.GetGeneralSettingsAsync();
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(settings.TimeZoneId);
        var todayStartUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(localToday, DateTimeKind.Unspecified), timeZone);
        var tomorrowStartUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(localToday.AddDays(1), DateTimeKind.Unspecified), timeZone);
        var (total, today, awaiting, completed) = await _repo.GetStatsAsync(todayStartUtc, tomorrowStartUtc);
        return new CheckInStatsDTO
        {
            TotalCheckIns = total,
            TodayCheckIns = today,
            AwaitingCheckIns = awaiting,
            CompletedToday = completed
        };
    }

    public async Task<(List<CheckInReadDTO> Items, int TotalCount)> GetCheckInsAsync(CheckInQueryDTO query)
    {
        var (entities, total) = await _repo.GetCheckInsAsync(
            query.Page, query.PageSize, query.Status, query.IntakeType, query.AdvisorId, query.Date);

        var dtos = await MapToReadDTOs(entities);
        return (dtos, total);
    }

    public async Task<(List<CheckInReadDTO> Items, int TotalCount)> SearchCheckInsAsync(CheckInSearchDTO query)
    {
        var (entities, total) = await _repo.SearchCheckInsAsync(
            query.SearchTerm, query.Page, query.PageSize, query.Status, query.IntakeType, query.AdvisorId, query.Date);

        var dtos = await MapToReadDTOs(entities);
        return (dtos, total);
    }

    public async Task<List<int>> GetUsedAppointmentIdsAsync()
    {
        return await _repo.GetUsedAppointmentIdsAsync();
    }

    public async Task<CheckInReadDTO?> GetCheckInAsync(int id)
    {
        var entity = await _repo.GetCheckInByIdAsync(id);
        if (entity == null) return null;

        var mapped = await MapToReadDTOs(new List<VehicleCheckIn> { entity });
        return mapped.FirstOrDefault();
    }

    public async Task<bool> CheckInExistsAsync(int checkInId)
    {
        return await _repo.CheckInExistsAsync(checkInId);
    }

    public async Task<CheckInStatusEnum.enStatus?> GetStatusByIdAsync(int checkInId)
    {
        return await _repo.GetStatusByIdAsync(checkInId);
    }

    // Returns every check-in matching the filters (paged internally) for CSV export.
    public async Task<List<CheckInReadDTO>> GetAllForExportAsync(CheckInQueryDTO query, string? searchTerm = null)
    {
        if (query == null) query = new CheckInQueryDTO();

        const int pageSize = 200;
        const int maxPages = 1000;
        var term = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();
        var all = new List<CheckInReadDTO>();

        for (var page = 1; page <= maxPages; page++)
        {
            List<VehicleCheckIn> entities;
            if (term != null)
                (entities, _) = await _repo.SearchCheckInsAsync(
                    term, page, pageSize, query.Status, query.IntakeType, query.AdvisorId, query.Date);
            else
                (entities, _) = await _repo.GetCheckInsAsync(
                    page, pageSize, query.Status, query.IntakeType, query.AdvisorId, query.Date);

            all.AddRange(await MapToReadDTOs(entities, includeImages: false));
            if (entities.Count < pageSize) break;
        }

        return all;
    }

    private async Task<List<CheckInReadDTO>> MapToReadDTOs(List<VehicleCheckIn> entities, bool includeImages = true)
    {
        var dtos = new List<CheckInReadDTO>();

        foreach (var e in entities)
        {
            var vehicle = e.Vehicle;
            var customer = e.Customer;
            var advisorName = e.CreatedBy?.User?.Person != null
                ? $"{e.CreatedBy.User.Person.FirstName} {e.CreatedBy.User.Person.LastName}"
                : null;

            var images = new List<DamageImageDTO>();
            if (includeImages && e.VehicleDamageImages != null)
            {
                foreach (var image in e.VehicleDamageImages.OrderBy(i => i.Id))
                {
                    images.Add(new DamageImageDTO
                    {
                        Id = image.Id,
                        Url = await _storage.GetReadUrlAsync(image.ImagePath),
                        Description = image.Description,
                        CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(image.CreatedAt)
                    });
                }
            }

            dtos.Add(new CheckInReadDTO
            {
                Id = e.Id,
                CustomerId = e.CustomerId,
                VehicleId = e.VehicleId,
                AppointmentId = e.AppointmentId,
                Notes = e.Notes,
                ComplaintIds = e.VehicleCheckInCustomerComplaints?
                    .Select(x => x.CustomerComplaintId).ToList() ?? new List<int>(),
                DamageImages = images,
                VehicleName = vehicle != null ? $"{vehicle.Company?.CompanyName} {vehicle.Model?.ModelName}" : null,
                LicensePlate = vehicle?.PlateNumber,
                CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : null,
                CustomerPhone = customer?.PhoneNumber,
                Mileage = vehicle?.Mileage,
                FuelLevel = (int)e.FuelLevel,
                IntakeType = e.AppointmentId.HasValue ? "Appointment" : "Walk-in",
                Received = await _generalSettingsService.ConvertUtcToLocalTimeAsync(e.CheckedInAt),
                CompletedAt = e.CompletedAt.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(e.CompletedAt.Value)
                    : null,
                Advisor = advisorName,
                Status = (Shared.Enums.CheckInStatusEnum.enStatus)e.Status
            });
        }

        return dtos;
    }

    public async Task<(bool Success, string? ErrorMessage, int CheckInId)> CreateCheckInAsync(CheckInCreateDTO dto, int createdByUserId)
    {
        if (dto == null) return (false, "Invalid payload", 0);

        // Validate fuel level
        if (dto.FuelLevel < 0 || dto.FuelLevel > 4)
            return (false, "Invalid fuel level", 0);

        // Look up employee by user ID
        var employee = await _employeeRepo.GetByUserIdAsync(createdByUserId);
        if (employee == null)
            return (false, "Employee not found", 0);

        var result = await _repo.CreateCheckInAsync(
            dto.AppointmentId,
            dto.VehicleId,
            dto.CustomerId,
            (byte)dto.FuelLevel,
            dto.Notes,
            dto.CheckInAt,
            employee.Id,
            dto.ComplaintIds);

        if (result > 0) return (true, null, result);

        return result switch
        {
            -1 => (false, "Vehicle not found", 0),
            -2 => (false, "Customer not found", 0),
            -3 => (false, "Customer and vehicle are not linked", 0),
            -4 => (false, "Appointment not found", 0),
            -5 => (false, "Appointment does not match customer/vehicle", 0),
            -6 => (false, "Complaint IDs required for walk-in check-in", 0),
            -7 => (false, "One or more complaints not found", 0),
            -8 => (false, "A check-in already exists for this appointment", 0),
            _ => (false, "Failed to create check-in", 0)
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateCheckInAsync(int id, CheckInUpdateDTO dto)
    {
        if (dto == null) return (false, "Invalid payload");

        // Validate fuel level
        if (dto.FuelLevel < 0 || dto.FuelLevel > 4)
            return (false, "Invalid fuel level");

        var result = await _repo.UpdateCheckInAsync(
            id,
            dto.AppointmentId,
            dto.VehicleId,
            dto.CustomerId,
            (byte)dto.FuelLevel,
            dto.Notes,
            dto.CheckInAt,
            (int)dto.Status,
            dto.ComplaintIds);

        if (result == 1) return (true, null);
        if (result == -1) return (false, "Check-in not found");
        if (result == -2) return (false, "Customer not found");
        if (result == -3) return (false, "Vehicle not found");
        if (result == -4) return (false, "Customer and vehicle are not linked");
        if (result == -5) return (false, "Appointment not found");
        if (result == -6) return (false, "Appointment does not match customer/vehicle");
        if (result == -8) return (false, "A check-in already exists for this appointment");
        return (false, "Failed to update check-in");
    }

    public async Task<(bool Success, string? ErrorMessage, DamageImageDTO? Image)> AddDamageImageAsync(
        int checkInId, Stream content, string fileName, string? contentType, long length, string? description)
    {
        if (!_storage.IsConfigured) return (false, "Image storage is not configured", null);
        if (length <= 0) return (false, "No image provided", null);
        if (length > MaxDamageImageBytes) return (false, "Image is too large (max 10 MB)", null);

        var extension = Path.GetExtension(fileName) ?? string.Empty;
        if (!AllowedImageExtensions.TryGetValue(extension, out var extensionContentType))
            return (false, "Unsupported image type. Use JPG, PNG or WEBP.", null);

        var trimmedContentType = contentType?.Trim();
        if (!string.IsNullOrEmpty(trimmedContentType)
            && !trimmedContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase)
            && !AllowedImageContentTypes.Contains(trimmedContentType))
        {
            return (false, "Unsupported image type. Use JPG, PNG or WEBP.", null);
        }

        if (!await _repo.CheckInExistsAsync(checkInId))
            return (false, "Check-in not found", null);

        var resolvedContentType = !string.IsNullOrEmpty(trimmedContentType)
            && AllowedImageContentTypes.Contains(trimmedContentType)
                ? trimmedContentType
                : extensionContentType;

        var blobName = $"checkins/{checkInId}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

        try
        {
            await _storage.UploadAsync(content, resolvedContentType, blobName);
        }
        catch
        {
            return (false, "Failed to upload image", null);
        }

        var createdAt = DateTime.UtcNow;
        var trimmedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        var imageId = await _repo.AddDamageImageAsync(checkInId, blobName, trimmedDescription);

        if (imageId <= 0)
        {
            // Never leave an orphaned blob behind when the row cannot be written.
            await _storage.DeleteAsync(blobName);
            return imageId == -1
                ? (false, "Check-in not found", null)
                : (false, "Failed to save image", null);
        }

        return (true, null, new DamageImageDTO
        {
            Id = imageId,
            Url = await _storage.GetReadUrlAsync(blobName),
            Description = trimmedDescription,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(createdAt)
        });
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteDamageImageAsync(int checkInId, int imageId)
    {
        // Delete the row first: a committed row must never point at a blob that is already gone.
        var imagePath = await _repo.DeleteDamageImageAsync(imageId, checkInId);
        if (imagePath is null) return (false, "Image not found");

        // Blob cleanup runs after the commit; if it fails the blob is orphaned, never the row.
        await _storage.DeleteAsync(imagePath);
        return (true, null);
    }
}