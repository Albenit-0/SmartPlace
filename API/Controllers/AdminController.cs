using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _service;

    public AdminController(IAdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var admins = await _service.GetAllAsync();

        return Ok(admins);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var admin = await _service.GetByIdAsync(id);

        if (admin == null)
            return NotFound();

        return Ok(admin);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAdminRequest request)
    {
        var created = await _service.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateAdminRequest request)
    {
        if (id != request.Id)
            return BadRequest("Route ID and request ID do not match.");

        try
        {
            var updated = await _service.UpdateAsync(request);

            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);

        return NoContent();
    }
}
