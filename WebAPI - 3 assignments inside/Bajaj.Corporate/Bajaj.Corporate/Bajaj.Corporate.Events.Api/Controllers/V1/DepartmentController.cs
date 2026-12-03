
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class DepartmentController : ControllerBase
{
    private readonly DepartmentService _departmentService;

    public DepartmentController(DepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    // GET: api/v1/Department
    [MapToApiVersion("1.0")]
    [HttpGet]
    public async Task<ActionResult<List<Department>>> GetAllDepartments()
    {
        var departments =
            await _departmentService.GetAllDepartmentsAsync();

        return Ok(departments);
    }

    // GET: api/v1/Department/1
    [MapToApiVersion("1.0")]
    [HttpGet("{departmentId:int}")]
    public async Task<ActionResult<Department>> GetDepartmentById(int departmentId)
    {
        var department =
            await _departmentService.GetDepartmentByIdAsync(departmentId);

        if (department == null)
            return NotFound($"Department with ID {departmentId} not found.");

        return Ok(department);
    }

    // POST: api/v1/Department
    [MapToApiVersion("1.0")]
    [HttpPost]
    public async Task<ActionResult<Department>> Post(Department department)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int result =
            await _departmentService.AddDepartmentAsync(department);

        if (result <= 0)
            return BadRequest("Department creation failed. Check OrganizationId.");

        return CreatedAtAction(
            nameof(GetDepartmentById),
            new
            {
                version = "1.0",
                departmentId = department.DepartmentId
            },
            department
        );
    }

    // PUT: api/v1/Department/1
    [MapToApiVersion("1.0")]
    [HttpPut("{departmentId:int}")]
    public async Task<IActionResult> Put(
        int departmentId,
        Department department)
    {
        var existingDepartment =
            await _departmentService.GetDepartmentByIdAsync(departmentId);

        if (existingDepartment == null)
            return NotFound($"Department with ID {departmentId} not found.");

        existingDepartment.OrganizationId = department.OrganizationId;
        existingDepartment.Name = department.Name;
        existingDepartment.Code = department.Code;

        int result =
            await _departmentService.UpdateDepartmentAsync(existingDepartment);

        if (result <= 0)
            return BadRequest("Department update failed. Check OrganizationId.");

        return NoContent();
    }

    // DELETE: api/v1/Department/1
    [MapToApiVersion("1.0")]
    [HttpDelete("{departmentId:int}")]
    public async Task<IActionResult> Delete(int departmentId)
    {
        int result =
            await _departmentService.DeleteDepartmentAsync(departmentId);

        if (result <= 0)
            return NotFound($"Department with ID {departmentId} not found.");

        return NoContent();
    }
}
