using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
public class FacilityController : BaseApiController
{
    private readonly IFacilityService _facilityService;

    public FacilityController(IFacilityService facilityService)
    {
        _facilityService = facilityService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Handle(await _facilityService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Handle(await _facilityService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFacilityRequest request)
    {
        return Handle(await _facilityService.CreateAsync(request));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateFacilityRequest request)
    {
        return Handle(await _facilityService.UpdateAsync(id, request));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return Handle(await _facilityService.DeleteAsync(id));
    }
}