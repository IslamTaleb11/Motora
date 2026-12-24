using BusinessLayer.DTOs.Appointments;
using DataAccessLayer.Repositories;
using DataAccessLayer.Models;
using BusinessLayer.DTOs;

namespace BusinessLayer.Services;

public class AppointmentService
{
    private readonly AppointmentRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public AppointmentService(AppointmentRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    /// <summary>
    /// Creates an appointment and returns tuple indicating result.
    /// AppointmentStatus enum exists in Shared.Enums but intentionally not used here for creation logic.
    /// </summary>
    public async Task<(bool Success, string? ErrorMessage, int AppointmentId)> CreateAppointmentAsync(AppointmentCreateDTO dto)
    {
        if (dto == null) return (false, "Invalid payload", 0);

        // DTO is expected to perform basic id validation (ModelState should be checked by controller).
        var result = await _repo.CreateAppointmentAsync(dto.CustomerId, dto.VehicleId, dto.DateTime, dto.ComplainIds);
        // No-op patch: preserve history without changing behavior

        if (result > 0) return (true, null, result);

        return result switch
        {
            -1 => (false, "Vehicle not found", 0),
            -2 => (false, "Customer not found", 0),
            -3 => (false, "Customer and vehicle are not linked", 0),
            -4 => (false, "Complaint not found", 0),
            _ => (false, "Failed to create appointment", 0)
        };
    }

    public async Task<List<AppointmentReadDTO>> GetAppointmentsAsync(BusinessLayer.DTOs.Appointments.AppointmentQueryDTO dto)
    {
        if (dto == null) return new List<AppointmentReadDTO>();

        byte? statusByte = dto.Status.HasValue ? (byte?)dto.Status.Value : null;
        var repoResult = await _repo.GetAppointmentsAsync(dto.Page, dto.PageSize, statusByte, dto.Date);
        var dtos = new List<AppointmentReadDTO>();

        foreach (var a in repoResult.Items)
        {
            dtos.Add(new AppointmentReadDTO
            {
                Id = a.Id,
                DateTime = await _generalSettingsService.ConvertUtcToLocalTimeAsync(a.DateTime),
                UpdatedAt = a.UpdatedAt.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(a.UpdatedAt.Value)
                    : null,
                IsActive = a.IsActive,
                Status = (Shared.Enums.AppointmentStatusEnum.enStatus)a.Status,
                CustomerId = a.Customer?.Id ?? 0,
                CustomerFirstName = a.Customer?.FirstName,
                CustomerLastName = a.Customer?.LastName,
                CustomerPhoneNumber = a.Customer?.PhoneNumber,
                VehicleId = a.Vehicle?.Id ?? 0,
                VehiclePlateNumber = a.Vehicle?.PlateNumber,
                VehicleYear = a.Vehicle?.Year,
                VehicleMake = a.Vehicle?.Make,
                VehicleModel = a.Vehicle?.Model,
                ComplaintNames = a.Complaints?.Select(c => c.Name).ToList() ?? new List<string>()
            });
        }

        return dtos;
    }

    public async Task<(List<AppointmentReadDTO>, int, int, int, int)> SearchAsync(BusinessLayer.DTOs.Appointments.AppointmentSearchDTO dto)
    {
        if (dto == null) return (new List<AppointmentReadDTO>(), 0, 0, 0, 0);

        byte? statusByte = dto.Status.HasValue ? (byte?)dto.Status.Value : null;
        var repoResult = await _repo.SearchAppointmentsAsync(dto.SearchTerm, dto.Page, dto.PageSize, statusByte, dto.Date);
        var dtos = new List<AppointmentReadDTO>();

        foreach (var a in repoResult.Items)
        {
            dtos.Add(new AppointmentReadDTO
            {
                Id = a.Id,
                DateTime = await _generalSettingsService.ConvertUtcToLocalTimeAsync(a.DateTime),
                UpdatedAt = a.UpdatedAt.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(a.UpdatedAt.Value)
                    : null,
                IsActive = a.IsActive,
                Status = (Shared.Enums.AppointmentStatusEnum.enStatus)a.Status,
                CustomerId = a.Customer?.Id ?? 0,
                CustomerFirstName = a.Customer?.FirstName,
                CustomerLastName = a.Customer?.LastName,
                CustomerPhoneNumber = a.Customer?.PhoneNumber,
                VehicleId = a.Vehicle?.Id ?? 0,
                VehiclePlateNumber = a.Vehicle?.PlateNumber,
                VehicleYear = a.Vehicle?.Year,
                VehicleMake = a.Vehicle?.Make,
                VehicleModel = a.Vehicle?.Model,
                ComplaintNames = a.Complaints?.Select(c => c.Name).ToList() ?? new List<string>()
            });
        }

        return (dtos, repoResult.TotalCount, repoResult.Confirmed, repoResult.Cancelled, repoResult.Completed);
    }

    public async Task<BusinessLayer.DTOs.Appointments.AppointmentCountsDTO> CountBreakdownAsync(BusinessLayer.DTOs.Appointments.AppointmentCountDTO dto)
    {
        if (dto == null) return new BusinessLayer.DTOs.Appointments.AppointmentCountsDTO();

        var (total, confirmed, cancelled, completed) = await _repo.CountBreakdownAsync(dto.SearchTerm, dto.Date);

        return new BusinessLayer.DTOs.Appointments.AppointmentCountsDTO
        {
            Total = total,
            Confirmed = confirmed,
            Cancelled = cancelled,
            Completed = completed
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateAppointmentAsync(int id, BusinessLayer.DTOs.Appointments.AppointmentUpdateDTO dto)
    {
        if (dto == null) return (false, "Invalid payload");

        // Map enum to byte
        var statusByte = (byte)dto.Status;

        var result = await _repo.UpdateAppointmentAsync(id, dto.DateTime, statusByte, dto.IsActive, dto.VehicleId, dto.ComplainIds);

        if (result == 1) return (true, null);
        if (result == -1) return (false, "Appointment not found");
        if (result == -2) return (false, "Complaint not found");
        if (result == -3) return (false, "Vehicle not found");
        if (result == -4) return (false, "Customer and vehicle are not linked");
        if(result == -5) return (false, "Invalid IsActive/date for past appointment");
        return (false, "Failed to update appointment");
    }
}
