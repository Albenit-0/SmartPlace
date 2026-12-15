using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
[Route("api/reservations")]
public class ReservationController : BaseApiController
{
    private readonly IReservationService _reservationService;

    public ReservationController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Handle(await _reservationService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Handle(await _reservationService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateReservationRequest request)
    {
        return Handle(await _reservationService.CreateAsync(request));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateReservationRequest request)
    {
        return Handle(await _reservationService.UpdateAsync(id, request));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return Handle(await _reservationService.DeleteAsync(id));
    }
}