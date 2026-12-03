
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class EmployeeController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    // GET: api/v1/Employee
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<Employee>>> GetAllEmployees()
    {
        var employees = await _employeeService.GetAllEmployeesAsync();

        return Ok(employees);
    }

    // GET: api/v1/Employee/1
    [MapToApiVersion("1.0")]
    [HttpGet("{employeeId:int}")]
    public async Task<ActionResult<Employee>> GetEmployeeById(int employeeId)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(employeeId);

        if (employee == null)
            return NotFound($"Employee with ID {employeeId} not found.");

        return Ok(employee);
    }

    // POST: api/v1/Employee
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<Employee>> Post(Employee employee)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result = await _employeeService.AddEmployeeAsync(employee);

        if (result <= 0)
            return BadRequest(
                "Employee creation failed. Check OrganizationId, DepartmentId and UserId.");

        return CreatedAtAction(
            nameof(GetEmployeeById),
            new
            {
                version = "1.0",
                employeeId = employee.EmployeeId
            },
            employee
        );
    }

    // PUT: api/v1/Employee/1
    [MapToApiVersion("1.0")]
    [HttpPut("{employeeId:int}")]
    public async Task<IActionResult> Put(int employeeId, Employee employee)
    {
        var existingEmployee =
            await _employeeService.GetEmployeeByIdAsync(employeeId);

        if (existingEmployee == null)
            return NotFound($"Employee with ID {employeeId} not found.");

        existingEmployee.OrganizationId = employee.OrganizationId;
        existingEmployee.DepartmentId = employee.DepartmentId;
        existingEmployee.UserId = employee.UserId;
        existingEmployee.EmployeeCode = employee.EmployeeCode;
        existingEmployee.FullName = employee.FullName;
        existingEmployee.Email = employee.Email;
        existingEmployee.IsActive = employee.IsActive;

        int result =
            await _employeeService.UpdateEmployeeAsync(existingEmployee);

        if (result <= 0)
            return BadRequest("Employee update failed. Check the referenced records.");

        return NoContent();
    }

    // DELETE: api/v1/Employee/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{employeeId:int}")]
    public async Task<IActionResult> Delete(int employeeId)
    {
        int result = await _employeeService.DeleteEmployeeAsync(employeeId);

        if (result <= 0)
            return NotFound($"Employee with ID {employeeId} not found.");

        return NoContent();
    }
}
