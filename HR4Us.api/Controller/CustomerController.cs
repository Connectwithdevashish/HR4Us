using HR4Us.api.Dtos;
using HR4Us.api.Services.CustomerServices;
using Microsoft.AspNetCore.Mvc;

namespace HR4Us.api.Controller
{
    [Route("api/CustomerApi")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(ICustomerService customerService, ILogger<CustomerController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        [HttpGet("GetAllCustomers")]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerService.GetAllAsync();
            _logger.LogInformation("Retrieved all customers successfully.");
            return Ok(customers);
        }

        [HttpGet("GetCustomerByCode/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return BadRequest("Code is required.");

            var dataFromCode = await _customerService.GetByCodeAsync(code);
            if (dataFromCode is null)
                return NotFound();

            _logger.LogInformation("Customer with code {Code} retrieved successfully.", code);
            return Ok(dataFromCode);
        }
        
        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> Create([FromBody] CustomerTableDto customerTableDto)
        {
            var custData = await _customerService.CreateAsync(customerTableDto);
            _logger.LogInformation("Customer created successfully.");
            return CreatedAtAction(nameof(GetAll), new { data = custData.StatusCode }, custData);
        }

        [HttpPut("UpdateCustomer")]
        public async Task<IActionResult> Update([FromBody] CustomerTableDto customerTableDto)
        {
            var updatedData = await _customerService.UpdateAsync(customerTableDto);
            _logger.LogInformation("Customer with code {Code} updated successfully.", customerTableDto.Code);
            return Ok(updatedData);
        }

        [HttpDelete("DeleteCustomer/{code}")]
        public async Task<IActionResult> Delete(string code)
        {
            await _customerService.DeleteAsync(code);
            _logger.LogInformation("Customer with code {Code} deleted successfully.", code);
            return NoContent();
        }
    }
}
