using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class EmployeePaymentService
    {
        private readonly EmployeePaymentRepository _repo;
        private readonly PayrollDetailService _payrollDetailService;

        public EmployeePaymentService(EmployeePaymentRepository repo, PayrollDetailService payrollDetailService)
        {
            _repo = repo;
            _payrollDetailService = payrollDetailService;
        }

        public async Task<(bool, EmployeePaymentsReponses)> CreateEmployeePayment(int payrollDetailId, int employeeId, int paymentMethodId, 
            int createdByEmployeeId,
            string? notes = null)
        {
            var payrollDetail = await _payrollDetailService.GetPayrollDetailByPayrollId(payrollDetailId, employeeId);

            if (payrollDetail == null)
            {
                return (false, EmployeePaymentsReponses.PayrollDetailNotFound);
            }

            if (await _repo.ExistsByPayrollDetailIdAsync(payrollDetailId))
            {
                return (false, EmployeePaymentsReponses.PaymentAlreadyExists);
            }

            payrollDetail.Status = PayrollDetailStatus.Paid;

            var employeePayment = new EmployeePayment
            {
                PayrollDetailId = payrollDetailId,
                PaymentMethodId = paymentMethodId,
                Amount = payrollDetail.NetAmount,
                PaymentDate = DateTime.UtcNow,
                Notes = notes,
                CreatedById = createdByEmployeeId,
                CreatedAt = DateTime.UtcNow
            };

            if (!await _repo.CreateEmployeePayment(employeePayment))
            {
                return (false, EmployeePaymentsReponses.Failed);
            }

            return (true, EmployeePaymentsReponses.Success);
        }
    }
}
