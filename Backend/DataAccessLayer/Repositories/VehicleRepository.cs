using DataAccessLayer.Models;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DataAccessLayer.Repositories;

public class VehicleRepository
{
    private readonly AppDbContext _db;

    public VehicleRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> VehicleExistsAsync(int vehicleId)
    {
        return await _db.Vehicles.AnyAsync(v => v.Id == vehicleId);
    }

    public async Task<int> CreateAndLinkToCustomersAsync(int companyId, int modelId, string plateNumber, short year, int mileage, IEnumerable<int> fuelTypeIds, IEnumerable<int> customerIds)
    {
        var distinctCustomerIds = customerIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (!distinctCustomerIds.Any()) return -3; // invalid/empty customers list

        // validate customers exist
        var existingCount = await _db.Customers.CountAsync(c => distinctCustomerIds.Contains(c.Id));
        if (existingCount != distinctCustomerIds.Count) return -2; // some customer not found

        // check duplicate plate
        var plateExists = await _db.Vehicles.AnyAsync(v => v.PlateNumber == plateNumber);
        if (plateExists) return -1; // duplicate plate

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var vehicle = new Vehicle
            {
                CompanyId = companyId,
                ModelId = modelId,
                PlateNumber = plateNumber,
                Year = year,
                Mileage = mileage,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _db.Vehicles.AddAsync(vehicle);
            await _db.SaveChangesAsync();

            var links = distinctCustomerIds.Select(cid => new CustomerVehicle { CustomerId = cid, VehicleId = vehicle.Id }).ToList();
            await _db.CustomerVehicles.AddRangeAsync(links);
            await _db.SaveChangesAsync();

            List<int> fuelTypeIdList = fuelTypeIds.Where(id => id > 0).Distinct().ToList() ?? new List<int>();

            // insert into VehicleFuels pivot table (mark provided fuel as primary)
            var fuelTypesLinks = fuelTypeIdList.Select((ftId, index) => new VehicleFuel
            {
                VehicleId = vehicle.Id,
                FuelTypeId = ftId,
                IsPrimary = index == 0 // mark the first provided fuel type as primary
            }).ToList();
            await _db.VehicleFuels.AddRangeAsync(fuelTypesLinks);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            return vehicle.Id;
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return 0;
        }
    }

    public async Task<List<VehicleSearchItemModel>> SearchAsync(string? searchTerm, int page, int pageSize,
        Shared.Enums.VehicleFilterEnum.enVehicleFilter filter, string make, string vehicleType, string fuelType)
    {
        var q = _db.Vehicles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var lower = searchTerm.ToLower();
            q = q.Where(v => (v.PlateNumber ?? string.Empty).ToLower().Contains(lower)
                          || (v.Company.CompanyName ?? string.Empty).ToLower().Contains(lower)
                          || (v.Model.ModelName ?? string.Empty).ToLower().Contains(lower));
        }

        switch (filter)
        {
            case Shared.Enums.VehicleFilterEnum.enVehicleFilter.Active:
                q = q.Where(v => v.IsActive);
                break;
            case Shared.Enums.VehicleFilterEnum.enVehicleFilter.Inactive:
                q = q.Where(v => !v.IsActive);
                break;
            default:
                break;
        }

        if (!string.IsNullOrWhiteSpace(make))
        {
            q = q.Where(v => v.Company.CompanyName == make);
        }

        if (!string.IsNullOrWhiteSpace(vehicleType))
        {
            q = q.Where(v => v.Model.Type.Name == vehicleType);
        }

        if (!string.IsNullOrWhiteSpace(fuelType))
        {
            q = q.Where(v => v.VehicleFuels.Any(vf => vf.FuelType.Name == fuelType));
        }

        var items = await q
            .OrderBy(v => v.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VehicleSearchItemModel
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber,
                Year = v.Year,
                Mileage = v.Mileage,
                CompanyName = v.Company.CompanyName,
                ModelName = v.Model.ModelName,
                FuelTypeNames = _db.VehicleFuels.Where(vf => vf.VehicleId == v.Id).Select(vf => vf.FuelType.Name).ToList(),
                VehicleType = v.Model.Type != null ? v.Model.Type.Name : string.Empty,
                CreatedAt = v.CreatedAt,
                LastVisit = _db.VehicleCheckIns.Where(vci => vci.VehicleId == v.Id).OrderByDescending(vci => vci.CheckedInAt).Select(vci => (DateTime?)vci.CheckedInAt).FirstOrDefault(),
                Owners = _db.CustomerVehicles.Where(cv => cv.VehicleId == v.Id).Select(cv => (cv.Customer.FirstName ?? string.Empty) + " " + (cv.Customer.LastName ?? string.Empty)).ToList(),
                IsActive = v.IsActive
            })
            .ToListAsync();
        return items;
    }
    public async Task<int> CountActiveAsync()
    {
        return await _db.Vehicles.CountAsync(v => v.IsActive);
    }

    public async Task<(List<VehicleListItemModel> Items, int Total)> GetPagedWithOwnersAsync(int page, int pageSize)
    {
        var total = await _db.Vehicles.CountAsync();

        var items = await _db.Vehicles
            .AsNoTracking()
            .OrderBy(v => v.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VehicleListItemModel
            {
                Id = v.Id,
                ModelCompany = (v.Company.CompanyName ?? string.Empty) + " - " + (v.Model.ModelName ?? string.Empty),
                PlateNumber = v.PlateNumber,
                Year = v.Year,
                VehicleType = v.Model.Type != null ? v.Model.Type.Name : string.Empty,
                FuelTypeNames = _db.VehicleFuels.Where(vf => vf.VehicleId == v.Id).Select(vf => vf.FuelType.Name).ToList(),
                Mileage = v.Mileage,
                Owners = _db.CustomerVehicles.Where(cv => cv.VehicleId == v.Id).Select(cv => (cv.Customer.FirstName ?? string.Empty) + " " + (cv.Customer.LastName ?? string.Empty)).ToList(),
                IsActive = v.IsActive,
                LastVisit = _db.VehicleCheckIns
                .Where(vci => vci.VehicleId == v.Id)
                .OrderByDescending(vci => vci.CheckedInAt)
                .Select(vci => (DateTime?)vci.CheckedInAt)
                .FirstOrDefault(),
                OwnerCount = _db.CustomerVehicles.Count(cv => cv.VehicleId == v.Id)
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<DataAccessLayer.Models.ServiceHistoryItemModel>> GetRepairHistoryAsync(int vehicleId, DataAccessLayer.Models.ServiceHistoryFilterDTO filter)
    {
        var query = _db.RepairOrders
            .AsNoTracking()
            .Where(ro => ro.VehicleInspection.VehicleCheckIn.VehicleId == vehicleId);

        // If a specific service id was provided, filter repair orders to those that include that service.
        if (filter.ServiceId.HasValue)
        {
            var serviceId = filter.ServiceId.Value;
            query = query.Where(ro => ro.RepairOrderServices.Any(rs => rs.ServiceId == serviceId));
        }

        // Optional free-text search: match against service names or part names in the repair order
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLower();
            query = query.Where(ro => ro.RepairOrderServices.Any(rs => (rs.Service.Name ?? string.Empty).ToLower().Contains(term))
                                     || ro.RepairOrderParts.Any(rp => (rp.Part.Name ?? string.Empty).ToLower().Contains(term)));
        }

        var items = await query
            .OrderByDescending(ro => ro.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(ro => new DataAccessLayer.Models.ServiceHistoryItemModel
            {
                OrderNumber = ro.OrderNumber,
                InspectedAt = ro.VehicleInspection.InspectedAt,
                TotalCost = ro.TotalPrice,
                Status = ro.Status.ToString()
            })
            .ToListAsync();

        return items;
    }

    // New: count repair history items for a vehicle with optional serviceId filter
    public async Task<int> GetRepairHistoryCountAsync(int vehicleId, int? serviceId)
    {
        var query = _db.RepairOrders
            .AsNoTracking()
            .Where(ro => ro.VehicleInspection != null && ro.VehicleInspection.VehicleCheckIn.VehicleId == vehicleId);

        if (serviceId.HasValue)
        {
            var sid = serviceId.Value;
            query = query.Where(ro => ro.RepairOrderServices.Any(rs => rs.ServiceId == sid));
        }

        return await query.CountAsync();
    }


    public async Task<List<VehicleListPagedModel>> GetPaged(int page, int pageSize,
        Shared.Enums.VehicleFilterEnum.enVehicleFilter filter, string make, string vehicleType, string fuelType)
    {
        IQueryable<Vehicle> query = _db.Vehicles;

        switch (filter)
        {
            case Shared.Enums.VehicleFilterEnum.enVehicleFilter.Active:
                query = query.Where(v => v.IsActive);
                break;
            case Shared.Enums.VehicleFilterEnum.enVehicleFilter.Inactive:
                query = query.Where(v => !v.IsActive);
                break;
            default:
                break;
        }

        if (!make.IsNullOrEmpty())
        {
            query = query.Where(v => v.Company.CompanyName.Contains(make));
        }

        if (!vehicleType.IsNullOrEmpty())
        {
            query = query.Where(v => v.Model.Type.Name == vehicleType);
        }

        if (!fuelType.IsNullOrEmpty())
        {
            query = query.Where(v => v.VehicleFuels.Any(vf => vf.FuelType.Name == fuelType));
        }

        query = query
            .AsNoTracking()
            .OrderBy(v => v.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var items = await query

            .Select(v => new VehicleListPagedModel
            {
                Id = v.Id,
                CompanyName = v.Company.CompanyName ?? string.Empty,
                ModelName = v.Model.ModelName ?? string.Empty,
                PlateNumber = v.PlateNumber,
                Year = v.Year,
                VehicleType = v.Model.Type != null ? v.Model.Type.Name : string.Empty,
                FuelTypeNames = _db.VehicleFuels.Where(vf => vf.VehicleId == v.Id).Select(vf => vf.FuelType.Name).ToList(),
                Mileage = v.Mileage,
                IsActive = v.IsActive,
                LastVisit = _db.VehicleCheckIns
                .Where(vci => vci.VehicleId == v.Id)
                .OrderByDescending(vci => vci.CheckedInAt)
                .Select(vci => (DateTime?)vci.CheckedInAt)
                .FirstOrDefault(),
                Owners = _db.CustomerVehicles.Where(cv => cv.VehicleId == v.Id).Select(cv => cv.Customer.FirstName + " " + cv.Customer.LastName).ToList()
            })
            .ToListAsync();


        return items;
    }




    public async Task<(int Total, int Active, int Inactive)> GetTableCountsAsync(string? make, string? vehicleType, string? fuelType, string? searchTerm)
    {
        IQueryable<Vehicle> query = _db.Vehicles;

        if (!string.IsNullOrWhiteSpace(make))
        {
            query = query.Where(v => v.Company.CompanyName.Contains(make));
        }
        if (!string.IsNullOrWhiteSpace(vehicleType))
        {
            query = query.Where(v => v.Model.Type.Name == vehicleType);
        }
        if (!string.IsNullOrWhiteSpace(fuelType))
        {
            query = query.Where(v => v.VehicleFuels.Where(vf => vf.FuelType.Name == fuelType).Any());
        }
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(v => v.PlateNumber.Contains(searchTerm) || v.Company.CompanyName.Contains(searchTerm) || v.Model.ModelName.Contains(searchTerm));
        }

        var total = await query.CountAsync();
        var active = await query.CountAsync(v => v.IsActive);
        var inactive = total - active;
        return (total, active, inactive);
    }

    public async Task<List<CompanyItemModel>> GetCompaniesAsync()
    {
        return await _db.VehicleCompanies
            .AsNoTracking()
            .OrderBy(c => c.CompanyName)
            .Select(c => new CompanyItemModel { Id = c.Id, CompanyName = c.CompanyName })
            .ToListAsync();
    }

    public async Task<List<ModelItemModel>> GetModelsAsync()
    {
        var q = _db.VehicleModels.AsNoTracking();

        return await q.OrderBy(m => m.ModelName)
            .Select(m => new ModelItemModel { Id = m.Id, ModelName = m.ModelName, CompanyId = m.CompanyId, TypeId = m.TypeId, typeName = m.Type.Name })
            .ToListAsync();
    }

    public async Task<List<FuelTypeItemModel>> GetFuelTypesAsync()
    {
        return await _db.FuelTypes.AsNoTracking()
            .OrderBy(f => f.Name)
            .Select(f => new FuelTypeItemModel { Id = f.Id, Name = f.Name })
            .ToListAsync();
    }

    public async Task<List<VehicleTypeItemModel>> GetVehicleTypesAsync()
    {
        return await _db.VehicleTypes.AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new VehicleTypeItemModel { Id = t.Id, Name = t.Name })
            .ToListAsync();
    }

    public async Task<bool> SetActiveAsync(int id, bool isActive)
    {
        var vehicle = await _db.Vehicles.FindAsync(id);
        if (vehicle is null) return false;

        vehicle.IsActive = isActive;
        _db.Vehicles.Update(vehicle);
        await _db.SaveChangesAsync();
        return true;
    }


    public async Task<(bool, Shared.Enums.VehicleUpdateResponseEnum.enResponse)> UpdateVehicleAsync(int id, int companyId, int modelId, string plateNumber, short year, int mileage,
        List<int> fuelTypeIds, bool isActive, List<int> ownersIds)
    {
        var vehicle = await _db.Vehicles.FindAsync(id);
        if (vehicle is null) return (false, Shared.Enums.VehicleUpdateResponseEnum.enResponse.NotFound);

        bool doesModelBelongToCompany = await _db.VehicleModels.AnyAsync(m => m.Id == modelId && m.CompanyId == companyId);
        if (!doesModelBelongToCompany) return (false, Shared.Enums.VehicleUpdateResponseEnum.enResponse.Conflict);

        // check duplicate plate (exclude current vehicle)
        var plateTaken = await _db.Vehicles.AnyAsync(v => v.PlateNumber == plateNumber && v.Id != id);
        if (plateTaken) return (false, Shared.Enums.VehicleUpdateResponseEnum.enResponse.ExistingPlate);

        var newFuelTypes = (fuelTypeIds ?? new List<int>()).Where(ftId => ftId > 0).Distinct().ToList();
        var newOwners = (ownersIds ?? new List<int>()).Where(oid => oid > 0).Distinct().ToList();

        // optional: validate fuel type ids exist
        if (newFuelTypes.Any())
        {
            // here EF Core counts rows whose IDs appear in newFuelTypes
            var foundCount = await _db.FuelTypes.CountAsync(f => newFuelTypes.Contains(f.Id));
            if (foundCount != newFuelTypes.Count) return (false, Shared.Enums.VehicleUpdateResponseEnum.enResponse.NotFound);
        }

        if (newOwners.Any())
        {
            var foundCount = await _db.Customers.CountAsync(c => newOwners.Contains(c.Id));
            if (foundCount != newOwners.Count) return (false, Shared.Enums.VehicleUpdateResponseEnum.enResponse.NotFound);
        }

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            vehicle.CompanyId = companyId;
            vehicle.ModelId = modelId;
            vehicle.PlateNumber = plateNumber;
            vehicle.Year = year;
            vehicle.Mileage = mileage;
            vehicle.IsActive = isActive;

            _db.Vehicles.Update(vehicle);
            await _db.SaveChangesAsync();

            // load existing fuel ids for this vehicle
            var existingFuelIds = await _db.VehicleFuels.Where(vf => vf.VehicleId == id).Select(vf => vf.FuelTypeId).ToListAsync();

            var existingOwnerIds = await _db.CustomerVehicles.Where(cv => cv.VehicleId == id).Select(cv => cv.CustomerId).ToListAsync();

            // if no change, nothing to do
            var setsFuelEqual = existingFuelIds.Count == newFuelTypes.Count && !existingFuelIds.Except(newFuelTypes).Any();
            var setsOwnersEqual = existingOwnerIds.Count == newOwners.Count && !existingOwnerIds.Except(newOwners).Any();
            if (setsFuelEqual && setsOwnersEqual)
            {
                await tx.CommitAsync();
                return (true, Shared.Enums.VehicleUpdateResponseEnum.enResponse.Success);
            }

            if (!setsFuelEqual)
            {
                // remove existing pivot entries
                var existingEntities = _db.VehicleFuels.Where(vf => vf.VehicleId == id);
                _db.VehicleFuels.RemoveRange(existingEntities);
                await _db.SaveChangesAsync();

                // insert new pivot entries; mark the first as primary if present
                var links = newFuelTypes.Select((ftId, idx) => new VehicleFuel
                {
                    VehicleId = id,
                    FuelTypeId = ftId,
                    IsPrimary = idx == 0
                }).ToList();

                if (links.Any())
                {
                    await _db.VehicleFuels.AddRangeAsync(links);
                    await _db.SaveChangesAsync();
                }
            }

            if (!setsOwnersEqual)
            {
                var existingEntities = _db.CustomerVehicles.Where(cv => cv.VehicleId == id);
                _db.CustomerVehicles.RemoveRange(existingEntities);

                var links = newOwners.Select(oid => new CustomerVehicle
                {
                    VehicleId = id,
                    CustomerId = oid
                }).ToList();

                if (links.Any())
                {
                    await _db.CustomerVehicles.AddRangeAsync(links);
                    await _db.SaveChangesAsync();
                }
            }


            await tx.CommitAsync();
            return (true, Shared.Enums.VehicleUpdateResponseEnum.enResponse.Success);
        }
        catch
        {
            try { await tx.RollbackAsync(); } catch { }
            return (false, Shared.Enums.VehicleUpdateResponseEnum.enResponse.DatabaseError);
        }
    }


    public async Task<List<VehicleOwnersListModel>?> GetVehicleOwnersAsync(int id)
    {
        var owners = await _db.CustomerVehicles.Where(v => v.VehicleId == id)
            .Select(v => new VehicleOwnersListModel { FullName = v.Customer.FirstName + " " + v.Customer.LastName, OwnerId = v.Customer.Id })
            .ToListAsync();
        return owners;
    }


    public async Task<int> GetCountsAsync()
    {
        return await _db.Vehicles.CountAsync();
    }


    public async Task<DataAccessLayer.Models.VehicleDetailsModel?> GetVehicleDetailsAsync(int vehicleId)
    {
        var vehicle = await _db.Vehicles
            .AsNoTracking()
            .Where(v => v.Id == vehicleId)
            .Select(v => new DataAccessLayer.Models.VehicleDetailsModel
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber,
                Year = v.Year,
                Mileage = v.Mileage,
                VehicleType = v.Model.Type.Name,
                FuelTypeNames = v.VehicleFuels.Select(vf => vf.FuelType.Name).ToList(),
                Manufacturer = v.Company.CompanyName,
                Model = v.Model.ModelName,
                IsActive = v.IsActive,
                CreatedAt = v.CreatedAt
            })
            .FirstOrDefaultAsync();

        return vehicle;
    }

    public async Task<DataAccessLayer.Models.VehicleStatisticsModel?> GetVehicleStatisticsAsync(int vehicleId)
    {
        // NOTE: VehicleInspections doesn't contain a VehicleId column; it links to a Vehicle through VehicleCheckIn.
        // Query by VehicleCheckIns and their related VehicleInspections to avoid EF generating invalid SQL.

        // 1) Current mileage - directly from Vehicles table
        var currentMileage = await _db.Vehicles
            .AsNoTracking()
            .Where(v => v.Id == vehicleId)
            .Select(v => (int?)v.Mileage)
            .FirstOrDefaultAsync();

        if (currentMileage == null)
            return null; // vehicle not found

        // 2) Base query: vehicle inspections for this vehicle (navigate via VehicleCheckIn)
        var inspectionsQuery = _db.VehicleInspections
            .AsNoTracking()
            .Where(vi => vi.VehicleCheckIn.VehicleId == vehicleId);

        // Total repairs: inspections that have a repair order and that repair order has an invoice
        var totalRepairs = await inspectionsQuery
            .Where(vi => vi.RepairOrder != null && vi.RepairOrder.RepairOrdersInvoice != null)
            .CountAsync();

        // Total visits: number of check-ins for this vehicle
        var totalVisits = await _db.VehicleCheckIns.CountAsync(vci => vci.VehicleId == vehicleId);

        // Last service: most recent inspectedAt value for this vehicle's inspections
        var lastService = await inspectionsQuery
            .Where(vi => vi.InspectedAt != null)
            .OrderByDescending(vi => vi.InspectedAt)
            .Select(vi => (DateTime?)vi.InspectedAt)
            .FirstOrDefaultAsync();

        // For TotalSpent we aggregate over distinct RepairOrders referenced by these inspections to avoid double counting.
        var repairOrdersQuery = inspectionsQuery
            .Where(vi => vi.RepairOrder != null)
            .Select(vi => vi.RepairOrder!)
            .Distinct();

        // 3a) Sum of pre-invoice (orders pre-invoice) payments
        var preInvoicePayments = await repairOrdersQuery
            .SelectMany(ro => ro.OrdersPreInvoicePayments)
            .SumAsync(pp => (decimal?)pp.Amount) ?? 0M;

        // 3b) Sum of payments applied to generated invoices
        var invoicePayments = await repairOrdersQuery
            .Where(ro => ro.RepairOrdersInvoice != null)
            .SelectMany(ro => ro.RepairOrdersInvoice!.RepairOrdersPayments)
            .SumAsync(p => (decimal?)p.Amount) ?? 0M;

        // 3c) Sum of refunds applied to those payments (to subtract from total spent)
        var refunds = await repairOrdersQuery
            .Where(ro => ro.RepairOrdersInvoice != null)
            .SelectMany(ro => ro.RepairOrdersInvoice!.RepairOrdersPayments)
            .SelectMany(p => p.PaymentRefunds)
            .SumAsync(r => (decimal?)r.Amount) ?? 0M;

        var totalSpent = preInvoicePayments + invoicePayments - refunds;

        return new DataAccessLayer.Models.VehicleStatisticsModel
        {
            CurrentMileage = currentMileage.Value,
            TotalRepairs = totalRepairs,
            TotalVisits = totalVisits,
            LastService = lastService,
            TotalSpent = totalSpent
        };
    }

    public async Task<List<DataAccessLayer.Models.AssociatedCustomerModel>> GetAssociatedCustomersAsync(int vehicleId)
    {
        return await _db.CustomerVehicles
            .AsNoTracking()
            .Where(cv => cv.VehicleId == vehicleId)
            .Select(cv => new DataAccessLayer.Models.AssociatedCustomerModel
            {
                CustomerId = cv.CustomerId,
                FirstName = cv.Customer.FirstName ?? string.Empty,
                LastName = cv.Customer.LastName ?? string.Empty,
                PhoneNumber = cv.Customer.PhoneNumber ?? string.Empty,
                Email = cv.Customer.Email
            })
            .Distinct()
            .ToListAsync();
    }

    // Return a paginated list of check-ins for a vehicle. Filters (dates, mechanic, status) were removed;
    // the method only uses Page and PageSize from the filter for pagination.
    public async Task<List<DataAccessLayer.Models.CheckInHistoryItemModel>> GetCheckInHistoryAsync(int vehicleId, CheckInHistoryFilterDTO filter)
    {
        var query = _db.VehicleCheckIns
            .AsNoTracking()
            .Where(vci => vci.VehicleId == vehicleId);

        var items = await query
            .OrderByDescending(vci => vci.CheckedInAt)
            .ThenBy(vci => vci.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(vci => new DataAccessLayer.Models.CheckInHistoryItemModel
            {
                CheckInId = vci.Id,
                CheckInDate = vci.CheckedInAt,
                MechanicName = vci.VehicleInspection != null && vci.VehicleInspection.Mechanic != null ?
                    (vci.VehicleInspection.Mechanic.User.Person.FirstName + " " + vci.VehicleInspection.Mechanic.User.Person.LastName) : null,
                Notes = vci.Notes
            })
            .ToListAsync();

        return items;
    }

    // New: count total check-ins for a vehicle (used for pagination)
    public async Task<int> GetCheckInHistoryCountAsync(int vehicleId)
    {
        return await _db.VehicleCheckIns
            .AsNoTracking()
            .CountAsync(vci => vci.VehicleId == vehicleId);
    }

    // Return the vehicle's check-ins, inspections and repair orders, newest first.
    public async Task<List<DataAccessLayer.Models.VehicleActivityItemModel>> GetActivityFeedAsync(int vehicleId, VehicleActivityFeedFilterDTO filter)
    {
        var checkIns = _db.VehicleCheckIns
            .AsNoTracking()
            .Where(vci => vci.VehicleId == vehicleId)
            .Select(vci => new DataAccessLayer.Models.VehicleActivityItemModel
            {
                Id = vci.Id,
                Type = "CheckIn",
                Timestamp = vci.CheckedInAt,
                StatusCode = vci.Status
            });

        var inspections = _db.VehicleInspections
            .AsNoTracking()
            .Where(vi => vi.VehicleCheckIn.VehicleId == vehicleId)
            .Select(vi => new DataAccessLayer.Models.VehicleActivityItemModel
            {
                Id = vi.Id,
                Type = "Inspection",
                Timestamp = vi.InspectedAt,
                StatusCode = vi.Status
            });

        var repairOrders = _db.RepairOrders
            .AsNoTracking()
            .Where(ro => ro.VehicleInspection.VehicleCheckIn.VehicleId == vehicleId)
            .Select(ro => new DataAccessLayer.Models.VehicleActivityItemModel
            {
                Id = ro.Id,
                Type = "RepairOrder",
                Timestamp = ro.CreatedAt,
                StatusCode = (int)ro.Status
            });

        return await checkIns
            .Concat(inspections)
            .Concat(repairOrders)
            .OrderByDescending(a => a.Timestamp)
            .ThenByDescending(a => a.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
    }

    // Count every event that appears in a vehicle's activity feed.
    public async Task<int> GetActivityFeedCountAsync(int vehicleId)
    {
        var checkIns = await _db.VehicleCheckIns
            .AsNoTracking()
            .CountAsync(vci => vci.VehicleId == vehicleId);

        var inspections = await _db.VehicleInspections
            .AsNoTracking()
            .CountAsync(vi => vi.VehicleCheckIn.VehicleId == vehicleId);

        var repairOrders = await _db.RepairOrders
            .AsNoTracking()
            .CountAsync(ro => ro.VehicleInspection.VehicleCheckIn.VehicleId == vehicleId);

        return checkIns + inspections + repairOrders;
    }

    public async Task<List<DataAccessLayer.Models.ActivityItemModel>> GetActivitiesAsync(int vehicleId)
    {
        // Union of Check-ins, RepairOrder creation, and Payments
        // Project to a simple anonymous shape first (all expressions must be translatable),
        // perform the set operations and ordering in the database, then materialize and
        // map to ActivityItemModel on the client to build descriptions.
        var checkIns = _db.VehicleCheckIns
            .Where(vci => vci.VehicleId == vehicleId)
            .Select(vci => new { ActivityType = "Check-In", Timestamp = vci.CheckedInAt, Amount = (decimal?)null });

        var repairOrders = _db.VehiclesRepairs
            .Where(vr => vr.RepairOrder.VehicleInspection.VehicleCheckIn.VehicleId == vehicleId)
            .Select(vr => new { ActivityType = "Repair Order Created", Timestamp = vr.StartDateTime, Amount = (decimal?)null });

        var payments = _db.RepairOrdersPayments
            .Where(p => p.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.VehicleId == vehicleId)
            .Select(p => new { ActivityType = "Payment", Timestamp = p.PaymentDate, Amount = (decimal?)p.Amount });

        var union = checkIns.Concat(repairOrders).Concat(payments);

        var items = await union
            .OrderByDescending(a => a.Timestamp)
            .Take(10)
            .ToListAsync();

        return items.Select(i => new DataAccessLayer.Models.ActivityItemModel
        {
            ActivityType = i.ActivityType,
            Timestamp = i.Timestamp,
            Description = i.ActivityType == "Payment" && i.Amount.HasValue ? $"Payment of {i.Amount.Value} received" :
                          i.ActivityType == "Check-In" ? "Vehicle checked in" : "Repair order created"
        }).ToList();
    }

}
