using Mal3ab.Api.Contracts;
using Mal3ab.Application.Features.Pitches.AddPricingRule;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mal3ab.Api.Controllers;

[ApiController]
[Route("api/pitches")]
public class PitchesController(ISender sender) : ControllerBase
{
    [Authorize(Roles = "Owner")]
    [HttpPost("{pitchId:guid}/pricing-rules")]
    public async Task<IActionResult> AddPricingRule(
        Guid pitchId, AddPricingRuleRequest request, CancellationToken ct)
    {
        var id = await sender.Send(
            new AddPricingRuleCommand(
                pitchId,
                request.DayOfWeek,
                request.StartTime,
                request.EndTime,
                request.PricePerHour),
            ct);

        return StatusCode(201, new IdResponse(id));
    }
}
