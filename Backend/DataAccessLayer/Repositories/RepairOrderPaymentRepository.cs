using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using System.Data;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderPaymentRepository
{
    private readonly AppDbContext _db;

    public RepairOrderPaymentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<RecordInvoicePaymentResult> RecordFullPaymentAsync(
        int invoiceId, int paymentMethodId, string? paymentReference)
    {
        await using var transaction = await _db.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var invoice = await _db.RepairOrdersInvoices
                .SingleOrDefaultAsync(item => item.Id == invoiceId);

            if (invoice is null)
                return RecordInvoicePaymentResult.InvoiceNotFound;

            if (invoice.Status == (byte)RepairOrderInvoiceStatus.Canceled)
                return RecordInvoicePaymentResult.InvoiceCanceled;

            if (invoice.Status == (byte)RepairOrderInvoiceStatus.Paid ||
                await _db.RepairOrdersPayments.AnyAsync(payment => payment.InvoiceId == invoiceId))
            {
                return RecordInvoicePaymentResult.InvoiceAlreadyPaid;
            }

            if (!await _db.PaymentMethods.AnyAsync(method => method.Id == paymentMethodId && method.IsActive))
                return RecordInvoicePaymentResult.PaymentMethodNotFound;

            var now = DateTime.UtcNow;
            invoice.Status = (byte)RepairOrderInvoiceStatus.Paid;
            invoice.UpdatedAt = now;

            await _db.RepairOrdersPayments.AddAsync(new RepairOrdersPayment
            {
                InvoiceId = invoiceId,
                Amount = invoice.TotalAmount,
                PaymentDate = now,
                PaymentMethodId = paymentMethodId,
                Notes = paymentReference,
                CreatedAt = now
            });

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return RecordInvoicePaymentResult.Success;
        }
        catch
        {
            await transaction.RollbackAsync();
            return RecordInvoicePaymentResult.Failed;
        }
    }

    public async Task<(List<CustomerPaymentListModel> Items, int TotalCount)> GetByCustomerAsync(
        int customerId, string? search, int pageNumber, int pageSize)
    {
        var query = _db.RepairOrdersPayments
            .AsNoTracking()
            .Where(payment => payment.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.CustomerId == customerId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();
            query = query.Where(payment =>
                payment.Invoice.RepairOrder.OrderNumber.Contains(searchTerm) ||
                (payment.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " +
                 payment.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.Customer.LastName).Contains(searchTerm) ||
                payment.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.Customer.Id.ToString().Contains(searchTerm));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(payment => payment.PaymentDate)
            .ThenByDescending(payment => payment.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(payment => new CustomerPaymentListModel
            {
                PaymentId = payment.Id,
                InvoiceId = payment.InvoiceId,
                InvoiceNumber = payment.Invoice.InvoiceNumber,
                RepairOrderId = payment.Invoice.RepairOrder.Id,
                RepairOrderNumber = payment.Invoice.RepairOrder.OrderNumber,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethodId = payment.PaymentMethodId,
                PaymentMethod = payment.PaymentMethod.Name,
                PaymentReference = payment.Notes,
                CustomerId = payment.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.CustomerId,
                CustomerName = payment.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " +
                               payment.Invoice.RepairOrder.VehicleInspection.VehicleCheckIn.Customer.LastName
            })
            .ToListAsync();

        return (items, totalCount);
    }
}
