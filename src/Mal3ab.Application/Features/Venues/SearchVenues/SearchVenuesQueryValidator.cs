using FluentValidation;

namespace Mal3ab.Application.Features.Venues.SearchVenues;

public class SearchVenuesQueryValidator : AbstractValidator<SearchVenuesQuery>
{
    public SearchVenuesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
        RuleFor(x => x.MaxPrice).GreaterThan(0).When(x => x.MaxPrice.HasValue);
        RuleFor(x => x.Format).IsInEnum().When(x => x.Format.HasValue);
    }
}
