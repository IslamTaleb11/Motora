using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public class EmployeePaymentRepository
    {
        private readonly AppDbContext _context;
        public EmployeePaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<bool> ExistsByPayrollDetailIdAsync(int payrollDetailId)
        {
            return _context.EmployeePayments
                .AsNoTracking()
                .AnyAsync(payment => payment.PayrollDetailId == payrollDetailId);
        }

        public async Task<bool> CreateEmployeePayment(EmployeePayment employeePayment)
        {
            _context.EmployeePayments.Add(employeePayment);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }
    }
}
