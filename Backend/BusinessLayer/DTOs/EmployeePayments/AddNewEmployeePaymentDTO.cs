using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.EmployeePayments
{
    public class AddNewEmployeePaymentDTO
    {
        [Required(ErrorMessage = "Payroll detail ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid payroll detail ID.")]
        public int PayrollDetailId { get; set; }

        [Required(ErrorMessage = "Payment method ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid payment method ID.")]
        public int PaymentMethodId { get; set; }

        [Required(ErrorMessage = "Employee ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Employee ID.")]
        public int EmployeeId { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
    }
}
