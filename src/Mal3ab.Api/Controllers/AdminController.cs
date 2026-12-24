using Mal3ab.Application.Features.Admin.ApproveVenue;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mal3ab.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController(ISender sender) : ControllerBase
{
    [HttpPost("venues/{venueId:guid}/approve")]
    public async Task<IActionResult> ApproveVenue(Guid venueId, CancellationToken ct)
    {
        await sender.Send(new ApproveVenueCommand(venueId), ct);
        return NoContent();
    }

    [Route("api/owner")]
    [Authorize(Roles = "Owner")]
    public async Task <IActionResult> AcceptOnePllayer(Guid venueId, CancellationToken ct)
    {
        await sender.Send(new ApproveVenueCommand(venueId), ct);
        return NoContent();
    }



}

