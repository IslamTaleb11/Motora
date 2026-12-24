using Azure;
using System;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using System.Linq.Expressions;

namespace DataAccessLayer.Repositories;

public class CustomerRepository
{
    private readonly AppDbContext _db;

    public CustomerRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(bool Success, string? ErrorMessage)> AddCustomerVehiclesAsync(List<int> customerIds, int vehicleId)
    {
        if (customerIds == null || customerIds.Count == 0)
            return (false, "No customer ids provided");

        // Ensure vehicle exists
        var vehicleExists = await _db.Vehicles.AnyAsync(v => v.Id == vehicleId);
        if (!vehicleExists) return (false, "Vehicle not found");

        var distinctCustomerIds = customerIds.Distinct().ToList();

        // Check all customers exist in a single query
        var existingCustomersCount = await _db.Customers.CountAsync(c => distinctCustomerIds.Contains(c.Id));
        if (existingCustomersCount != distinctCustomerIds.Count)
            return (false, "One or more customers not found");

        // Check if any of the customers already linked to the vehicle
        var alreadyLinked = await _db.CustomerVehicles
            .Where(cv => cv.VehicleId == vehicleId && distinctCustomerIds.Contains(cv.CustomerId))
            .Select(cv => cv.CustomerId)
            .ToListAsync();

        if (alreadyLinked.Any())
        {
            var ids = string.Join(",", alreadyLinked);
            return (false, $"Customers already linked: {ids}");
        }

        // Create links
        var links = distinctCustomerIds.Select(cid => new CustomerVehicle { CustomerId = cid, VehicleId = vehicleId }).ToList();
        await _db.CustomerVehicles.AddRangeAsync(links);
        await _db.SaveChangesAsync();

        return (true, null);
    }

    private async Task<List<CustomerListItemModel>> GetAll(int page, int pageSize, CustomerSortEnum.CustomerSort sort)
    {
        List<CustomerListItemModel> customers;
        IQueryable<Customer> q = _db.Customers.AsNoTracking();

        switch (sort)
        {
            case CustomerSortEnum.CustomerSort.Name:
                q = q.OrderBy(c => c.FirstName).ThenBy(c => c.LastName);
                break;
            case CustomerSortEnum.CustomerSort.LastVisit:
                q = q.OrderBy(c => _db.VehicleCheckIns.Where(vc => vc.CustomerId == c.Id).Max(vc => (DateTime?)vc.CheckedInAt));
                break;
            case CustomerSortEnum.CustomerSort.Vehicles:
                q = q.OrderByDescending(c => _db.CustomerVehicles.Count(cv => cv.CustomerId == c.Id));
                break;
            default:
                q = q.OrderBy(c => c.Id);
                break;
        }

        customers = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemModel
            {
                Id = c.Id,
                CustomerCode = c.CustomerCode,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                IsActive = c.IsActive,
                VehiclesCount = _db.CustomerVehicles
                    .Count(cv => cv.CustomerId == c.Id),

                LastVisit = _db.VehicleCheckIns
                    .Where(vc => vc.CustomerId == c.Id)
                    .Max(vc => (DateTime?)vc.CheckedInAt)
            })
            .ToListAsync();

        return customers;
    }

    public async Task<(List<CustomerListItemModel> Items, int Total, int Active, int Inactive)> SearchPagedAsync(string searchTerm, int page, int pageSize, CustomerFilterEnum.CustomerFilter filter, CustomerSortEnum.CustomerSort sort)
    {
        var query = _db.Customers.AsNoTracking();

        // apply active/inactive filter
        if (filter == CustomerFilterEnum.CustomerFilter.Active)
            query = query.Where(c => c.IsActive);
        else if (filter == CustomerFilterEnum.CustomerFilter.Inactive)
            query = query.Where(c => !c.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var qLower = searchTerm.ToLower();
            query = query.Where(c =>
                (c.CustomerCode ?? string.Empty).ToLower().Contains(qLower) ||
                (c.PhoneNumber ?? string.Empty).ToLower().Contains(qLower) ||
                ((c.FirstName ?? string.Empty) + " " + (c.LastName ?? string.Empty)).ToLower().Contains(qLower)
            );
        }

        var (total, active, inactive) = await GetCountsAsyncForSearch(searchTerm);

        switch (sort)
        {
            case CustomerSortEnum.CustomerSort.Name:
                query = query.OrderBy(c => c.FirstName).ThenBy(c => c.LastName);
                break;
            case CustomerSortEnum.CustomerSort.LastVisit:
                query = query.OrderBy(c => _db.VehicleCheckIns.Where(vc => vc.CustomerId == c.Id).Max(vc => (DateTime?)vc.CheckedInAt));
                break;
            case CustomerSortEnum.CustomerSort.Vehicles:
                query = query.OrderByDescending(c => _db.CustomerVehicles.Count(cv => cv.CustomerId == c.Id));
                break;
            default:
                query = query.OrderBy(c => c.Id);
                break;
        }

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemModel
            {
                Id = c.Id,
                CustomerCode = c.CustomerCode,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                IsActive = c.IsActive,
                VehiclesCount = _db.CustomerVehicles.Count(cv => cv.CustomerId == c.Id),
                LastVisit = _db.VehicleCheckIns.Where(vc => vc.CustomerId == c.Id).Max(vc => (DateTime?)vc.CheckedInAt)
            })
            .ToListAsync();

        return (items, total, active, inactive);
    }


    private async Task<List<CustomerListItemModel>> GetActive(int page, int pageSize, CustomerSortEnum.CustomerSort sort)
    {
        List<CustomerListItemModel> customers;
        IQueryable<Customer> q = _db.Customers.AsNoTracking().Where(c => c.IsActive);

        switch (sort)
        {
            case CustomerSortEnum.CustomerSort.Name:
                q = q.OrderBy(c => c.FirstName).ThenBy(c => c.LastName);
                break;
            case CustomerSortEnum.CustomerSort.LastVisit:
                q = q.OrderBy(c => _db.VehicleCheckIns.Where(vc => vc.CustomerId == c.Id).Max(vc => (DateTime?)vc.CheckedInAt));
                break;
            case CustomerSortEnum.CustomerSort.Vehicles:
                q = q.OrderBy(c => _db.CustomerVehicles.Count(cv => cv.CustomerId == c.Id));
                break;
            default:
                q = q.OrderBy(c => c.Id);
                break;
        }

        customers = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemModel
            {
                Id = c.Id,
                CustomerCode = c.CustomerCode,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                IsActive = c.IsActive,
                VehiclesCount = _db.CustomerVehicles
                    .Count(cv => cv.CustomerId == c.Id),

                LastVisit = _db.VehicleCheckIns
                    .Where(vc => vc.CustomerId == c.Id)
                    .Max(vc => (DateTime?)vc.CheckedInAt)
            })
            .ToListAsync();

        return customers;
    }

    private async Task<List<CustomerListItemModel>> GetInActive(int page, int pageSize, CustomerSortEnum.CustomerSort sort)
    {
        List<CustomerListItemModel> customers;

        IQueryable<Customer> q = _db.Customers.AsNoTracking().Where(c => !c.IsActive);

        switch (sort)
        {
            case CustomerSortEnum.CustomerSort.Name:
                q = q.OrderBy(c => c.FirstName).ThenBy(c => c.LastName);
                break;
            case CustomerSortEnum.CustomerSort.LastVisit:
                q = q.OrderBy(c => _db.VehicleCheckIns.Where(vc => vc.CustomerId == c.Id).Max(vc => (DateTime?)vc.CheckedInAt));
                break;
            case CustomerSortEnum.CustomerSort.Vehicles:
                q = q.OrderBy(c => _db.CustomerVehicles.Count(cv => cv.CustomerId == c.Id));
                break;
            default:
                q = q.OrderBy(c => c.Id);
                break;
        }

        customers = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerListItemModel
            {
                Id = c.Id,
                CustomerCode = c.CustomerCode,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                IsActive = c.IsActive,
                VehiclesCount = _db.CustomerVehicles
                    .Count(cv => cv.CustomerId == c.Id),

                LastVisit = _db.VehicleCheckIns
                    .Where(vc => vc.CustomerId == c.Id)
                    .Max(vc => (DateTime?)vc.CheckedInAt)
            })
            .ToListAsync();

        return customers;
    }

    public async Task<List<CustomerListItemModel>> GetPagedAsync(int page, int pageSize, CustomerFilterEnum.CustomerFilter filter, CustomerSortEnum.CustomerSort sort)
    {

        List<CustomerListItemModel> customers;

        switch(filter)
        {
            case CustomerFilterEnum.CustomerFilter.Active:
                customers = await GetActive(page, pageSize, sort);
                break;
            case CustomerFilterEnum.CustomerFilter.Inactive:
                customers = await GetInActive(page, pageSize, sort);
                break;
            default:
                customers = await GetAll(page, pageSize, sort);
                break;
        }

        return customers;
    }

    // The repository exposes a single paged method that accepts an optional predicate
    // from the service layer so filtering is executed in the database without
    // duplicating projection logic.



    //public async Task<int> GetTotalCountAsync(CustomerFilterEnum.CustomerFilter filter)
    //{
    //    switch (filter)
    //    {
    //        case CustomerFilterEnum.CustomerFilter.Active:
    //            return await _db.Customers.CountAsync(c => c.IsActive);
    //        case CustomerFilterEnum.CustomerFilter.Inactive:
    //            return await _db.Customers.CountAsync(c => !c.IsActive);
    //        default:
    //            return await _db.Customers.CountAsync();
    //    }
    //}

    public async Task<(int total, int active, int inactive)> GetCountsAsync()
    {
        var total = await _db.Customers.CountAsync();
        var active = await _db.Customers.CountAsync(c => c.IsActive);
        var inactive = await _db.Customers.CountAsync(c => !c.IsActive);
        return (total, active, inactive);
    }

    public async Task<(int total, int active, int inactive)> GetCountsAsyncForSearch(string searchTerm)
    {
        searchTerm = searchTerm.ToLower();
        var total = await _db.Customers.Where(c => c.FirstName.Contains(searchTerm) || c.LastName.Contains(searchTerm) || c.CustomerCode.Contains(searchTerm)).CountAsync();
        var active = await _db.Customers.Where(c => c.FirstName.Contains(searchTerm) || c.LastName.Contains(searchTerm) || c.CustomerCode.Contains(searchTerm)).CountAsync(c => c.IsActive);
        var inactive = await _db.Customers.Where(c => c.FirstName.Contains(searchTerm) || c.LastName.Contains(searchTerm) || c.CustomerCode.Contains(searchTerm)).CountAsync(c => !c.IsActive);
        return (total, active, inactive);
    }

    public async Task<CustomerDetailsModel?> GetDetailsAsync(int customerId)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .Where(c => c.Id == customerId)
            .Select(c => new CustomerDetailsModel
            {
                Id = c.Id,
                CustomerCode = c.CustomerCode,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                SecondaryPhoneNumber = c.SecondaryPhoneNumber,
                Email = c.Email,
                Address = c.Address,
                Notes = c.Notes,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                VehiclesCount = _db.CustomerVehicles.Count(cv => cv.CustomerId == c.Id)
            })
            .FirstOrDefaultAsync();

        return customer;
    }

    public async Task<List<VehicleListItemModel>> GetVehiclesByCustomerPagedAsync(int customerId, int page, int pageSize)
    {
        var qry = _db.Vehicles
            .AsNoTracking()
            .Where(v => v.CustomerVehicles.Any(cv => cv.CustomerId == customerId));

        var items = await qry
            .OrderBy(v => v.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
                .Select(v => new VehicleListItemModel
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber,
                Year = v.Year,
                Mileage = v.Mileage,
                CompanyId = v.CompanyId,
                CompanyName = v.Company.CompanyName,
                ModelId = v.ModelId,
                ModelName = v.Model.ModelName,
                FuelTypeNames = _db.VehicleFuels.Where(vf => vf.VehicleId == v.Id).Select(vf => vf.FuelType.Name).Distinct().ToList(),
                VehicleType = v.Model.Type != null ? v.Model.Type.Name : string.Empty,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync();

        return items;
    }

    public async Task<bool> AddCustomerVehicleAsync(int customerId, int vehicleId)
    {
        // validate existence
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists) return false;

        var vehicleExists = await _db.Vehicles.AnyAsync(v => v.Id == vehicleId);
        if (!vehicleExists) return false;

        // avoid duplicate - use shared relationship check
        var already = await IsCustomerLinkedToVehicleAsync(customerId, vehicleId);
        if (already) return false;

        var link = new CustomerVehicle
        {
            CustomerId = customerId,
            VehicleId = vehicleId
        };

        await _db.CustomerVehicles.AddAsync(link);
        await _db.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Checks whether the given customer and vehicle are linked in CustomerVehicles pivot table.
    /// Reuse this method across the codebase to validate customer-vehicle relationships.
    /// </summary>
    public async Task<bool> IsCustomerLinkedToVehicleAsync(int customerId, int vehicleId)
    {
        return await _db.CustomerVehicles.AnyAsync(cv => cv.CustomerId == customerId && cv.VehicleId == vehicleId);
    }

    public async Task<(bool, Shared.Enums.CustomerUpdateResponseEnum.enResponse)> UpdateCustomerAsync(int id, string firstName, string lastName, string primaryPhone, string? secondaryPhone, string? email, bool isActive, string? address, string? notes)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null) return (false, Shared.Enums.CustomerUpdateResponseEnum.enResponse.NotFound);

        if (!string.IsNullOrWhiteSpace(email))
        {
            var emailLower = email.ToLower();
            var emailTaken = await _db.Customers.AnyAsync(c => (c.Email ?? string.Empty).ToLower() == emailLower && c.Id != id);
            if (emailTaken) return (false, Shared.Enums.CustomerUpdateResponseEnum.enResponse.ExistingEmail);
        }

        customer.FirstName = firstName;
        customer.LastName = lastName;
        customer.PhoneNumber = primaryPhone;
        customer.SecondaryPhoneNumber = secondaryPhone;
        customer.Email = email;
        customer.IsActive = isActive;
        customer.Address = address;
        customer.Notes = notes;
        customer.UpdatedAt = DateTime.UtcNow;

        _db.Customers.Update(customer);
        await _db.SaveChangesAsync();
        return (true, Shared.Enums.CustomerUpdateResponseEnum.enResponse.Success);
    }

    public async Task<int> AddCustomerAsync(string firstName, string lastName, string phoneNumber, string? secondaryPhone, string? email, string? address, string? notes)
    {
        // if email provided ensure it's not already taken
        if (!string.IsNullOrWhiteSpace(email))
        {
            var emailLower = email.ToLower();
            var exists = await _db.Customers.AnyAsync(c => (c.Email ?? string.Empty).ToLower() == emailLower);
            if (exists)
            {
                // signal caller that email is already taken
                return -1;
            }
        }
        // Use transaction so INSERT and subsequent UPDATE are atomic
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                SecondaryPhoneNumber = secondaryPhone,
                Email = email,
                Address = address,
                Notes = notes,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                // provide a unique non-null placeholder for CustomerCode so DB constraints are satisfied
                CustomerCode = System.Guid.NewGuid().ToString()
            };

            await _db.Customers.AddAsync(customer);
            await _db.SaveChangesAsync();

            // set CustomerCode based on id: CUS-{id:D6}
            customer.CustomerCode = $"CUS-{customer.Id:D6}";
            _db.Customers.Update(customer);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            return customer.Id;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return 0; // indicate failure
        }
    }
}
