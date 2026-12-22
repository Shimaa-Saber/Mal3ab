using Mal3ab.Application.Common.Models;
using Mal3ab.Domain.Enums;
using MediatR;

namespace Mal3ab.Application.Features.Venues.SearchVenues;

public record SearchVenuesQuery(
    string? Area,
    PitchFormat? Format,
    decimal? MaxPrice,
    int Page = 1,
    int PageSize = 10) : IRequest<PagedResult<VenueListItemResponse>>;
