using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
[Route("api/workspacetypes")]
public class WorkspaceTypeController : BaseApiController
{
    private readonly IWorkspaceTypeService _workspaceTypeService;

    public WorkspaceTypeController(IWorkspaceTypeService workspaceTypeService)
    {
        _workspaceTypeService = workspaceTypeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Handle(await _workspaceTypeService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Handle(await _workspaceTypeService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkspaceTypeRequest request)
    {
        return Handle(await _workspaceTypeService.CreateAsync(request));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateWorkspaceTypeRequest request)
    {
        return Handle(await _workspaceTypeService.UpdateAsync(id, request));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return Handle(await _workspaceTypeService.DeleteAsync(id));
    }
}