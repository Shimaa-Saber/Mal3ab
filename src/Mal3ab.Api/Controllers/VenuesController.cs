using Mal3ab.Api.Contracts;
using Mal3ab.Application.Features.Venues.AddPitch;
using Mal3ab.Application.Features.Venues.CreateVenue;
using Mal3ab.Application.Features.Venues.GetVenueDetails;
using Mal3ab.Application.Features.Venues.SearchVenues;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mal3ab.Api.Controllers;

[ApiController]
[Route("api/venues")]
public class VenuesController(ISender sender) : ControllerBase
{
    [Authorize(Roles = "Owner")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateVenueCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return StatusCode(201, new IdResponse(id));
    }

    [Authorize(Roles = "Owner")]
    [HttpPost("{venueId:guid}/pitches")]
    public async Task<IActionResult> AddPitch(
    Guid venueId, AddPitchRequest request, CancellationToken ct)
    {
        var id = await sender.Send(
            new AddPitchCommand(venueId, request.Name, request.Format, request.Surface), ct);

        return StatusCode(201, new IdResponse(id));
    }


    [AllowAnonymous]
    [HttpGet("{venueId:guid}")]
    public async Task<IActionResult> GetById(Guid venueId, CancellationToken ct)
    {
        var venue = await sender.Send(new GetVenueDetailsQuery(venueId), ct);
        return Ok(venue);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchVenuesQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return Ok(result);
    }
}
