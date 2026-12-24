import http from './http.js'

export async function calculateEmployeePayroll(periodStart) {
  const response = await http.post('/repair-order-employee-earnings/calculate', {
    PeriodStart: periodStart,
  })
  return response.data
}

export async function createEmployeePayment({ payrollDetailId, employeeId, paymentMethodId, notes }) {
  const response = await http.post('/EmployeePayments', {
    PayrollDetailId: payrollDetailId,
    EmployeeId: employeeId,
    PaymentMethodId: paymentMethodId,
    Notes: notes || null,
  })
  return response.data
}
