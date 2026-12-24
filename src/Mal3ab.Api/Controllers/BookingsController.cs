using Mal3ab.Api.Contracts;
using Mal3ab.Application.Features.Bookings.CreateBooking;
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
}
