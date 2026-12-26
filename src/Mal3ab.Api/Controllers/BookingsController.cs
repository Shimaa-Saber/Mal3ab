using Mal3ab.Api.Contracts;
using Mal3ab.Application.Features.Bookings.CreateBooking;
using Mal3ab.Application.Features.Bookings.GetBookingDetails;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mal3ab.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize(Roles = "Player")]
public class BookingsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return StatusCode(201, new IdResponse(id));
    }

    [HttpGet("{bookingId:guid}")]
    public async Task<IActionResult> GetById(Guid bookingId, CancellationToken ct)
    {
        var booking = await sender.Send(new GetBookingDetailsQuery(bookingId), ct);
        return Ok(booking);
    }
}
