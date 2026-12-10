using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
public class PaymentsController(IPaymentService service) : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Handle(await service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) =>
        Handle(await service.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create(CreatePaymentRequest request) =>
        Handle(await service.CreateAsync(request));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePaymentRequest request) =>
        Handle(await service.UpdateAsync(id, request));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        Handle(await service.DeleteAsync(id));
}
