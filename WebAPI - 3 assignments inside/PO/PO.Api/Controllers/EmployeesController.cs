using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController(EmployeeService _employeeService)
    : ControllerBase
{
    // 1. Get all employees
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Employee>>> Get()
    {
        var employees = await _employeeService.GetAllEmployeeAsync();

        if (employees.Count > 0)
        {
            return Ok(employees);
        }

        return NoContent();
    }

    // 2. Get employee by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> Get(int id)
    {
        var employee =
            await _employeeService.GetEmployeeDetailsAsync(id);

        if (employee != null)
        {
            return Ok(employee);
        }

        return NotFound(new
        {
            Message = "Employee not found!"
        });
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Employee>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var employees =
                await _employeeService.GetPagedEmployeeAsync(parameters);

            return Ok(employees);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Register employee
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Employee>> Post(Employee employee)
    {
        int result =
            await _employeeService.RegisterEmployee(employee);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = employee.Id },
                employee);
        }

        return BadRequest(new
        {
            Message = "Employee registration failed! Please retry."
        });
    }

    // 5. Update employee
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut]
    public async Task<ActionResult> Put(Employee employee)
    {
        var existingEmployee =
            await _employeeService.GetEmployeeDetailsAsync(employee.Id);

        if (existingEmployee == null)
        {
            return NotFound(new
            {
                Message = "Employee not found!"
            });
        }

        existingEmployee.Name = employee.Name;
        existingEmployee.Email = employee.Email;
        existingEmployee.Phone = employee.Phone;
        existingEmployee.Designation = employee.Designation;

        await _employeeService.ModifyEmployee(existingEmployee);

        return NoContent();
    }

    // 6. Delete employee
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        int result = await _employeeService.DeleteEmployee(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound(new
        {
            Message = "Employee not found!"
        });
    }
}