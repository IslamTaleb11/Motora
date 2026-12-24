using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using DataAccessLayer.Models;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderInvoiceRepository
{
    private readonly AppDbContext _db;

    public RepairOrderInvoiceRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistsByRepairOrderIdAsync(int repairOrderId)
    {
        return _db.RepairOrdersInvoices
            .AsNoTracking()
            .AnyAsync(invoice => invoice.RepairOrderId == repairOrderId);
    }

    public async Task<(List<CompletedRepairInvoiceListModel> Items, int TotalCount)> GetCompletedAsync(
        CompletedRepairInvoiceFilter filter, int pageNumber, int pageSize)
    {
        var query = BuildCompletedQuery(filter, includePaymentFilters: true);
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(order => order.VehiclesRepair!.EndDateTime)
            .ThenByDescending(order => order.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(order => new CompletedRepairInvoiceListModel
            {
                InvoiceId = order.RepairOrdersInvoice!.Id,
                InvoiceNumber = order.RepairOrdersInvoice.InvoiceNumber,
                InvoiceDate = order.RepairOrdersInvoice.CreatedAt,
                TotalAmount = order.RepairOrdersInvoice.TotalAmount,
                PaymentStatus = (RepairOrderInvoiceStatus)order.RepairOrdersInvoice.Status,
                PaymentMethod = order.RepairOrdersInvoice.RepairOrdersPayments
                    .OrderByDescending(payment => payment.PaymentDate)
                    .Select(payment => payment.PaymentMethod.Name)
                    .FirstOrDefault(),
                VehicleRepairId = order.VehiclesRepair!.Id,
                RepairOrderId = order.Id,
                RepairOrderNumber = order.OrderNumber,
                CompletionDate = order.VehiclesRepair.EndDateTime!.Value,
                CustomerId = order.VehicleInspection.VehicleCheckIn.CustomerId,
                CustomerName = order.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " +
                               order.VehicleInspection.VehicleCheckIn.Customer.LastName,
                CustomerPhone = order.VehicleInspection.VehicleCheckIn.Customer.PhoneNumber,
                VehicleId = order.VehicleInspection.VehicleCheckIn.VehicleId,
                VehicleMake = order.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName,
                VehicleModel = order.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName,
                VehicleRegistrationNumber = order.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber
            })
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<CompletedRepairInvoicesSummaryModel> GetCompletedStatisticsAsync()
    {
        var summary = await _db.RepairOrders
            .AsNoTracking()
            .Where(order => order.VehiclesRepair != null &&
                            order.VehiclesRepair.Status == (byte)VehicleRepairStatus.Completed &&
                            order.VehiclesRepair.EndDateTime != null &&
                            order.RepairOrdersInvoice != null)
            .GroupBy(_ => 1)
            .Select(group => new CompletedRepairInvoicesSummaryModel
            {
                TotalCompletedRepairs = group.Count(),
                UnpaidInvoicesCount = group.Count(order =>
                    order.RepairOrdersInvoice!.Status == (byte)RepairOrderInvoiceStatus.Unpaid),
                PaidInvoicesCount = group.Count(order =>
                    order.RepairOrdersInvoice!.Status == (byte)RepairOrderInvoiceStatus.Paid),
                TotalOutstandingAmount = group
                    .Where(order => order.RepairOrdersInvoice!.Status == (byte)RepairOrderInvoiceStatus.Unpaid)
                    .Sum(order => (decimal?)order.RepairOrdersInvoice!.TotalAmount) ?? 0m
            })
            .SingleOrDefaultAsync();

        return summary ?? new CompletedRepairInvoicesSummaryModel();
    }

    private IQueryable<RepairOrder> BuildCompletedQuery(
        CompletedRepairInvoiceFilter filter, bool includePaymentFilters)
    {
        var query = _db.RepairOrders
            .AsNoTracking()
            .Where(order => order.VehiclesRepair != null &&
                            order.VehiclesRepair.Status == (byte)VehicleRepairStatus.Completed &&
                            order.VehiclesRepair.EndDateTime != null &&
                            order.RepairOrdersInvoice != null);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(order =>
                order.RepairOrdersInvoice!.InvoiceNumber.Contains(search) ||
                order.OrderNumber.Contains(search) ||
                (order.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " +
                 order.VehicleInspection.VehicleCheckIn.Customer.LastName).Contains(search) ||
                order.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber.Contains(search));
        }

        if (filter.CompletionDateFrom.HasValue)
            query = query.Where(order => order.VehiclesRepair!.EndDateTime >= filter.CompletionDateFrom.Value.Date);

        if (filter.CompletionDateTo.HasValue)
        {
            var endDateExclusive = filter.CompletionDateTo.Value.Date.AddDays(1);
            query = query.Where(order => order.VehiclesRepair!.EndDateTime < endDateExclusive);
        }

        if (includePaymentFilters)
        {
            if (filter.PaymentStatus.HasValue)
            {
                query = query.Where(order =>
                    order.RepairOrdersInvoice!.Status == (byte)filter.PaymentStatus.Value);
            }

            if (filter.PaymentMethodId.HasValue)
            {
                query = query.Where(order => order.RepairOrdersInvoice!.RepairOrdersPayments
                    .Any(payment => payment.PaymentMethodId == filter.PaymentMethodId.Value));
            }
        }

        return query;
    }

    public async Task<RepairOrdersInvoice> CreateAsync(RepairOrdersInvoice invoice)
    {
        var servicesTotal = await _db.RepairOrderServices.
            Where(s => s.RepairOrderId == invoice.RepairOrderId && s.RepairOrder.Status == (byte)RepairOrderStatus.Accepted).
            SumAsync(s => s.TotalPrice);

        var partsTotal = await _db.RepairOrderParts.
            Where(p => p.RepairOrderId == invoice.RepairOrderId && p.RepairOrder.Status == (byte)RepairOrderStatus.Accepted)
            .Select(p => p.TotalPrice).SumAsync();

        var amendmentServicesTotal = await _db.RepairOrderAmendmentServices.
            Where(a => a.Amendment.RepairOrderId == invoice.RepairOrderId && a.Amendment.Status == (byte)RepairOrderStatus.Accepted)
            .Select(a => a.TotalPrice).SumAsync();

        var amendmentPartsTotal = await _db.RepairOrderAmendmentParts.
            Where(a => a.Amendment.RepairOrderId == invoice.RepairOrderId && a.Amendment.Status == (byte)RepairOrderStatus.Accepted)
            .Select(a => a.TotalPrice).SumAsync();

        invoice.TotalAmount = servicesTotal + partsTotal + amendmentServicesTotal + amendmentPartsTotal;

        await _db.RepairOrdersInvoices.AddAsync(invoice);
        await _db.SaveChangesAsync();
        return invoice;
    }

    public async Task<bool> UpdateInvoiceNumberAsync(RepairOrdersInvoice invoice)
    {
        invoice.UpdatedAt = DateTime.UtcNow;
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<RepairOrderInvoiceModel?> GetInvoiceDetails(int invoiceId)
    {
        return await _db.RepairOrders
            .AsNoTracking()
            .Where(ro => ro.RepairOrdersInvoice != null && ro.RepairOrdersInvoice.Id == invoiceId)
            .Select(ro => new RepairOrderInvoiceModel
            {
                WorkshopName = "Motora",
                WorkshopLogoUrl = string.Empty,
                WorkshopAddress = string.Empty,
                WorkshopPhoneNumber = string.Empty,
                InvoiceId = ro.RepairOrdersInvoice!.Id,
                InvoiceNumber = ro.RepairOrdersInvoice.InvoiceNumber,
                InvoiceDate = ro.RepairOrdersInvoice.CreatedAt,
                Status = (RepairOrderInvoiceStatus)ro.RepairOrdersInvoice.Status,
                PaymentMethod = ro.RepairOrdersInvoice.RepairOrdersPayments
                    .OrderByDescending(payment => payment.PaymentDate)
                    .Select(payment => payment.PaymentMethod.Name)
                    .FirstOrDefault(),
                PaymentDate = ro.RepairOrdersInvoice.RepairOrdersPayments
                    .OrderByDescending(payment => payment.PaymentDate)
                    .Select(payment => (DateTime?)payment.PaymentDate)
                    .FirstOrDefault(),
                PaymentReference = ro.RepairOrdersInvoice.RepairOrdersPayments
                    .OrderByDescending(payment => payment.PaymentDate)
                    .Select(payment => payment.Notes)
                    .FirstOrDefault(),
                RepairOrderId = ro.Id,
                RepairOrderNumber = ro.OrderNumber,
                CompletionDate = ro.VehiclesRepair!.EndDateTime,
                CustomerName = ro.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " +
                               ro.VehicleInspection.VehicleCheckIn.Customer.LastName,
                CustomerPhoneNumber = ro.VehicleInspection.VehicleCheckIn.Customer.PhoneNumber,
                CustomerAddress = ro.VehicleInspection.VehicleCheckIn.Customer.Address,
                VehicleMake = ro.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName,
                VehicleModel = ro.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName,
                RegistrationNumber = ro.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber,
                MileageAtCheckIn = ro.VehicleInspection.VehicleCheckIn.Vehicle.Mileage,
                OriginalServices = ro.RepairOrderServices.Select(service => new RepairInvoiceLineModel
                {
                    Description = service.Service.Name,
                    Quantity = service.Quantity,
                    UnitPrice = service.UnitPrice,
                    Total = service.TotalPrice
                }).ToList(),
                OriginalParts = ro.RepairOrderParts.Select(part => new RepairInvoiceLineModel
                {
                    Description = part.Part.Name,
                    Quantity = part.Quantity,
                    UnitPrice = part.UnitPrice,
                    Total = part.TotalPrice
                }).ToList(),
                AdditionalAmendments = ro.RepairOrderAmendments
                    .Where(amendment => amendment.Status == (byte)RepairOrderStatus.Accepted)
                    .Select(amendment => new RepairInvoiceAmendmentModel
                    {
                        Reason = amendment.Reason,
                        Notes = amendment.Notes,
                        ReasonOrDescription = amendment.Notes,
                        Services = amendment.Services.Select(service => new RepairInvoiceLineModel
                        {
                            Description = service.Service.Name,
                            Quantity = service.Quantity,
                            UnitPrice = service.UnitPrice,
                            Total = service.TotalPrice
                        }).ToList(),
                        Parts = amendment.Parts.Select(part => new RepairInvoiceLineModel
                        {
                            Description = part.Part.Name,
                            Quantity = part.Quantity,
                            UnitPrice = part.UnitPrice,
                            Total = part.TotalPrice
                        }).ToList(),
                        Subtotal = amendment.TotalAmount
                    }).ToList(),
                OriginalServicesTotal = ro.RepairOrderServices.Sum(service => service.TotalPrice),
                OriginalPartsTotal = ro.RepairOrderParts.Sum(part => part.TotalPrice),
                AdditionalServicesTotal = ro.RepairOrderAmendments
                    .Where(amendment => amendment.Status == (byte)RepairOrderStatus.Accepted)
                    .SelectMany(amendment => amendment.Services)
                    .Sum(service => service.TotalPrice),
                AdditionalPartsTotal = ro.RepairOrderAmendments
                    .Where(amendment => amendment.Status == (byte)RepairOrderStatus.Accepted)
                    .SelectMany(amendment => amendment.Parts)
                    .Sum(part => part.TotalPrice),
                TotalAmount = ro.RepairOrderServices.Sum(service => service.TotalPrice) +
                              ro.RepairOrderParts.Sum(part => part.TotalPrice) +
                              ro.RepairOrderAmendments
                                  .Where(amendment => amendment.Status == (byte)RepairOrderStatus.Accepted)
                                  .SelectMany(amendment => amendment.Services)
                                  .Sum(service => service.TotalPrice) +
                              ro.RepairOrderAmendments
                                  .Where(amendment => amendment.Status == (byte)RepairOrderStatus.Accepted)
                                  .SelectMany(amendment => amendment.Parts)
                                  .Sum(part => part.TotalPrice),
                AmountPaid = _db.RepairOrdersPayments
                    .Where(payment => payment.InvoiceId == invoiceId)
                    .Sum(payment => (decimal?)payment.Amount) ?? 0m
            })
            .SingleOrDefaultAsync();
    }

    public async Task<RepairOrderInvoiceModel?> GetInvoiceDetailsByRepairOrderId(int repairOrderId)
    {
        var invoiceId = await _db.RepairOrdersInvoices
            .AsNoTracking()
            .Where(invoice => invoice.RepairOrderId == repairOrderId)
            .OrderByDescending(invoice => invoice.Id)
            .Select(invoice => (int?)invoice.Id)
            .FirstOrDefaultAsync();

        return invoiceId.HasValue ? await GetInvoiceDetails(invoiceId.Value) : null;
    }
}
