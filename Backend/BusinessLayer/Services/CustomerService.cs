using Azure;
using BusinessLayer.DTOs.Customers;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Shared.Enums;
namespace BusinessLayer.Services;

public class CustomerService
{
    private readonly CustomerRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public CustomerService(CustomerRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<List<CustomerListDTO>> GetPagedAsync(int page, int pageSize, CustomerFilterEnum.CustomerFilter filter, CustomerSortEnum.CustomerSort sort)
    {
        var customers = await _repo.GetPagedAsync(page, pageSize, filter, sort);
        var dtos = new List<CustomerListDTO>();

        foreach (var c in customers)
        {
            dtos.Add(new CustomerListDTO
            {
                Id = c.Id,
                CustomerCode = c.CustomerCode,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                IsActive = c.IsActive,
                Email = c.Email,
                VehiclesCount = c.VehiclesCount,
                LastVisit = c.LastVisit.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(c.LastVisit.Value)
                    : null
            });
        }

        return dtos;
    }

    public async Task<CustomerCountsDTO> GetCountsAsync()
    {
        var (total, active, inactive) = await _repo.GetCountsAsync();
        return new CustomerCountsDTO
        {
            Total = total,
            Active = active,
            Inactive = inactive
        };
    }

    public async Task<CustomerDetailsDTO?> GetDetailsAsync(int customerId)
    {
        var model = await _repo.GetDetailsAsync(customerId);
        if (model is null) return null;

        return new CustomerDetailsDTO
        {
            Id = model.Id,
            CustomerCode = model.CustomerCode,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhoneNumber = model.PhoneNumber,
            SecondaryPhoneNumber = model.SecondaryPhoneNumber,
            Email = model.Email,
            Address = model.Address,
            Notes = model.Notes,
            IsActive = model.IsActive,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(model.CreatedAt),
            VehiclesCount = model.VehiclesCount
        };
    }

    public async Task<List<BusinessLayer.DTOs.Vehicles.VehicleListDTO>> GetVehiclesByCustomerPagedAsync(int customerId, int page, int pageSize)
    {
        var items = await _repo.GetVehiclesByCustomerPagedAsync(customerId, page, pageSize);
        var dtos = new List<BusinessLayer.DTOs.Vehicles.VehicleListDTO>();
        foreach (var v in items)
        {
            dtos.Add(new BusinessLayer.DTOs.Vehicles.VehicleListDTO
            {
            Id = v.Id,
            PlateNumber = v.PlateNumber,
            Year = v.Year,
            Mileage = v.Mileage,
            CompanyName = v.CompanyName,
            ModelName = v.ModelName,
            FuelTypeNames = v.FuelTypeNames ?? new List<string>(),
            VehicleType = v.VehicleType,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(v.CreatedAt)
            });
        }

        return dtos;
    }

    public async Task<(List<CustomerListDTO>, int, int, int)  > SearchPagedAsync(string searchTerm, int page, int pageSize, CustomerFilterEnum.CustomerFilter filter, CustomerSortEnum.CustomerSort sort)
    {
        var (items, total, active, inactive) = await _repo.SearchPagedAsync(searchTerm, page, pageSize, filter, sort);

        var dtos = new List<CustomerListDTO>();
        foreach (var c in items)
        {
            dtos.Add(new CustomerListDTO
            {
            Id = c.Id,
            CustomerCode = c.CustomerCode,
            FirstName = c.FirstName,
            LastName = c.LastName,
            PhoneNumber = c.PhoneNumber,
            Email = c.Email,
            IsActive = c.IsActive,
            VehiclesCount = c.VehiclesCount,
            LastVisit = c.LastVisit.HasValue
                 ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(c.LastVisit.Value)
                : null
            });
        }

        var result = new List<CustomerListDTO>(dtos);

        return (result, total, active, inactive);


    }

    public async Task<bool> AddVehicleToCustomerAsync(int customerId, int vehicleId)
    {
        return await _repo.AddCustomerVehicleAsync(customerId, vehicleId);
    }

    public async Task<(bool Success, string? ErrorMessage)> AddVehiclesToCustomersAsync(List<int> customerIds, int vehicleId)
    {
        return await _repo.AddCustomerVehiclesAsync(customerIds, vehicleId);
    }

    public async Task<(bool, Shared.Enums.CustomerUpdateResponseEnum.enResponse)> UpdateCustomerAsync(int id, BusinessLayer.DTOs.Customers.CustomerUpdateDTO dto)
    {
        var (success, response) = await _repo.UpdateCustomerAsync(id,
            dto.FirstName,
            dto.LastName,
            dto.PrimaryPhone,
            dto.SecondaryPhone,
            dto.Email,
            dto.CustomerStatus,
            dto.Address,
            dto.Notes);
        return (success, response);
    }

    public async Task<int> AddCustomerAsync(BusinessLayer.DTOs.Customers.CustomerCreateDTO dto)
    {
        return await _repo.AddCustomerAsync(dto.FirstName, dto.LastName, dto.PhoneNumber, dto.SecondaryPhoneNumber, dto.Email, dto.Address, dto.Notes);
    }
}
