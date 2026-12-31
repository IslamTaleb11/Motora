using BusinessLayer.Authorization;
using BusinessLayer.DTOs.EmployeePayments;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Shared.Enums;
using PresentationLayer.Helpers;

namespace PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeePaymentsController : ControllerBase
    {
        private readonly EmployeePaymentService _employeePaymentService;

        public EmployeePaymentsController(EmployeePaymentService employeePaymentService)
        {
            _employeePaymentService = employeePaymentService;
        }

        [HttpPost]
        [SwaggerOperation(Summary = "CreatePayment endpoint", Description = "Executes the CreatePayment endpoint.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [Authorize(Policy = Permissions.EmployeePaymentsRecord)]
        public async Task<IActionResult> CreatePayment([FromBody] AddNewEmployeePaymentDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var authenticatedEmployeeId = AuthenticatedUserClaims.GetEmployeeId(User);
            if (!authenticatedEmployeeId.HasValue)
            {
                return Unauthorized(new { Message = "Authenticated employee is required." });
            }

            var (_, response) = await _employeePaymentService.CreateEmployeePayment(request.PayrollDetailId, request.EmployeeId, request.PaymentMethodId,
                authenticatedEmployeeId.Value, request.Notes);

            return response switch
            {
                EmployeePaymentsReponses.Success => Ok(new { Message = "Payment created successfully." }),
                EmployeePaymentsReponses.PayrollDetailNotFound => NotFound(new { Message = "Payroll detail not found." }),
                EmployeePaymentsReponses.PaymentAlreadyExists => Conflict(new { Message = "Payment already exists for this payroll detail." }),
                EmployeePaymentsReponses.Failed => StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Failed to create payment." }),
                _ => StatusCode(StatusCodes.Status500InternalServerError, new { Message = "An unexpected error occurred." })
            };
        }
    }
}
